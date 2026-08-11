<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_TBankReconciliation.aspx.cs"
    Inherits="DentaSoft.Account.pg_fi_acc_TBankReconciliation" Theme="MetaCubeSkin"
    StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnExcel_1") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmTBankReconciliation" runat="server" defaultbutton="btnrdwinclose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
            ClientEvents-OnRequestStart="gridRequestStart" EnablePageHeadUpdate="false">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdBankReconcilition">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnok" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnTransactionNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTransactionNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTransactionNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblTransactionNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblTransactionNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtBankCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBank" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBookBalance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBankBalance" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnBankDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblBookBalance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBankBalance" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="imgbtnBank">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBank" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBookBalance" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBankBalance" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnGetData">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReceiptRoute">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblBank" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBank" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnok">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpSelectAll">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBankReconcilationSearchInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSelectAll" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpTransactionDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBankReconcilition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="BANK RECONCILIATION" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlBankReconcilationInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                    AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged" TabIndex="1"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnit_click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblNumberingType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="Finance_Combo"
                                    HighlightTemplatedItems="true" OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged"
                                    AutoPostBack="true" TabIndex="2">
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
                                <telerik:RadTextBox ID="txtNumberingTypeDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfNumberingTypeID" runat="server" />
                                <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                                <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTransactionNumber" runat="server" Text="Voucher Number" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTransactionNumber" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" TabIndex="3">
                                </telerik:RadTextBox>
                                <asp:ImageButton TabIndex="-1" ID="imgbtnTransactionNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnTransactionNumber_click" />
                                <asp:HiddenField ID="hdfTransactionNumberID" runat="server" />
                                <asp:HiddenField ID="hdfRefrenceID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblTransactionDate" runat="server" Text="Voucher Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                            <asp:TextBox ID="txtTransactionDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="4" />
                            <asp:Calendar ID="calTransactionDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calTransactionDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceTransactionDate" runat="server" TargetControlID="txtTransactionDate"
                                PopupControlID="calTransactionDate" BehaviorID="TransactionDate" />
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpTransactionDate" runat="server" SkinID="Finance_DTP" TabIndex="4"
                                    AutoPostBack="true" OnSelectedDateChanged="dtpTransactionDate_SelectedDateChanged">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Ref. entry no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" TabIndex="6">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblReferenceEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_DTP" TabIndex="7">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader1" runat="server" Text="Search Criteria" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel" TabIndex="-1"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlBankReconcilationSearchInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr style="display: none;">
                            <td>
                                <asp:Label ID="lblReceiptRoute" runat="server" Text="Receipt route" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbReceiptRoute" runat="server" SkinID="Finance_Combo" AutoPostBack="True" Enabled="false"
                                    OnSelectedIndexChanged="cmbReceiptRoute_SelectedIndexChanged" TabIndex="16">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblBank" runat="server" Text="Bank" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtBankCode" runat="server" SkinID="Finance_Text_Mid" AutoPostBack="true"
                                    OnTextChanged="txtBankCode_TextChanged" AutoCompleteType="Disabled" TabIndex="9">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnBank" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnBank_click" />
                                <asp:HiddenField ID="hdfBankID" runat="server" />
                                <asp:HiddenField ID="hdfCashID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtBank" runat="server" SkinID="Finance_Text_ReadOnly" AutoCompleteType="Disabled"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblType" runat="server" Text="Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbType" runat="server" SkinID="Finance_Combo" TabIndex="10">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblOption" runat="server" Text="Option"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOption" runat="server" SkinID="Finance_Combo" TabIndex="11">
                                </telerik:RadComboBox>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Trans. Date From"></asp:Label>
                            </td>

                            <td>
                                <telerik:RadDatePicker ID="dtpTransactionFrom" runat="server" SkinID="Finance_DTP" TabIndex="13">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Trans. Date To"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadDatePicker ID="dtpTransactionTo" runat="server" SkinID="Finance_DTP" TabIndex="14">
                                </telerik:RadDatePicker>
                            </td>



                            <td>
                                <asp:Label ID="lblEffectivefrom" runat="server" Text="Instr. Date From"></asp:Label>
                            </td>

                            <td>
                                <telerik:RadDatePicker ID="dtpEffectivefrom" runat="server" SkinID="Finance_DTP" TabIndex="15">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="Label6" runat="server" Text="Instr. Date To"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEffectiveto" runat="server" SkinID="Finance_DTP" TabIndex="16">
                                </telerik:RadDatePicker>
                            </td>

                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblRefNumber" runat="server" Text="Transaction Number"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRefNumber" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" TabIndex="17">
                                </telerik:RadTextBox>
                            </td>

                            <td style="display: none;">
                                <asp:Label ID="lblRefDate" runat="server" Text="Transaction Date"></asp:Label>
                            </td>
                            <td style="display: none;">
                                <telerik:RadDatePicker ID="dtpRefdate" runat="server" SkinID="Finance_DTP" TabIndex="18">
                                </telerik:RadDatePicker>
                            </td>

                            <td>
                                <asp:Label ID="lblInstrumentNumber" runat="server" Text="Instrument Number"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtInstrumentNumber" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" TabIndex="19">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblNetAmount" runat="server" Text="Amount"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtNetAmount" runat="server" SkinID="Finance_Text_Mid"
                                    EnabledStyle-HorizontalAlign="Right" TabIndex="20">
                                </telerik:RadNumericTextBox>
                            </td>
                            <td>
                                <asp:Button ID="btnGetData" runat="server" Text="Get Details" ValidationGroup="GetValidation"
                                    OnClick="btnGetData_Click" CommandName="GetData" CssClass="btn_TurGreen" Width="76%"
                                    TabIndex="21" />
                            </td>
                        </tr>



                        <tr style="display: none;">
                            <td>
                                <asp:Label ID="lblFinancialYear" runat="server" Text="Financial year"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtFinancialYear" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtFinancialYear_TextChanged"
                                    TabIndex="12">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnFinancialYear" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnFinancialYear_Click" />
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtFinancialYearDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfYearID" runat="server" />
                            </td>

                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Transaction Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <table class="PanelTable">
                <tr>
                    <td class="TD1_1"></td>
                    <td class="TD1_2"></td>
                    <td class="TD1_4"></td>
                    <td class="TD1_3"></td>
                    <td class="TD1_6"></td>
                    <td class="TD1_5"></td>
                    <td class="TD1_8"></td>
                    <td class="TD1_7"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSelectAll" runat="server" Text="Set Bank Date"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="dtpSelectAll" runat="server" SkinID="Finance_DTP" TabIndex="22">
                        </telerik:RadDatePicker>
                    </td>
                    <td>
                        <asp:Button ID="btnok" runat="server" Text="Set All" OnClick="btnok_Click" TabIndex="23" CssClass="btn_TurGreen"/>
                    </td>


                    <td>
                        <asp:FileUpload ID="fuBtnUpload" runat="server" />
                    </td>
                    <td>&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                    <td>
                        <asp:Button ID="btnAttached" runat="server" Text="Attach" CssClass="btn_TurGreen" OnClick="btnAttached_Click" ValidationGroup="SavingValidation" />
                    </td>
                    <td>&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                </tr>
            </table>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdBankReconcilition" runat="server" SkinID="Finance_Grid_Without_Height_NoAddRow_Paging_New"
                                AllowMultiRowEdit="true" Height="260px" OnPreRender="grdBankReconcilition_PreRender"
                                TabIndex="24" OnNeedDataSource="grdBankReconcilition_NeedDataSource" OnItemDataBound="grdBankReconcilition_ItemDataBound"
                                AllowPaging="true" PageSize="50" OnPageIndexChanged="grdBankReconcilition_PageIndexChanged" OnItemCommand="grdBankReconcilition_ItemCommand"
                                OnItemCreated="grdBankReconcilition_ItemCreated"
                                ShowFooter="false" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">
                                <ExportSettings FileName="BankReconciliation">
                                    <Excel Format="Html" FileExtension="xls" />
                                </ExportSettings>
                                <MasterTableView EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle"
                                    CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found." GridLines="Both"
                                    GroupLoadMode="Client" ShowGroupFooter="true">
                                    <CommandItemTemplate>
                                        <asp:Button ID="gridBtnExcell" CommandName="ExportToExcel" runat="server"
                                            Text="Export to Excel Raw Data" CssClass="btn_Red" OnClick="gridBtnExcel_Click" />
                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                            Text="Export to Excel (Bulk Upload Format)" /><%--OnClick="gridBtnExcel_Click"--%>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="35px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-Height="7px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="grdBankReconcilition_ToggleRowSelection" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" OnCheckedChanged="grdBankReconcilition_ToggleSelectedState" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="BankReconciliationDetailID" UniqueName="BankReconciliationDetailID"
                                            Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            ReadOnly="true" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="BankReconciliationID" UniqueName="BankReconciliationID"
                                            Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocSoftwareSubComponentID" UniqueName="RefDocSoftwareSubComponentID"
                                            Visible="false" ReadOnly="true" DataType="System.Int16" />
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            ReadOnly="true" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" ReadOnly="true" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="RefDocSoftwareSubComponent" UniqueName="RefDocSoftwareSubComponent"
                                            HeaderText="Transaction Type" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true"
                                            ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Transaction No."
                                            HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="RefDocDate" UniqueName="RefDocDate" HeaderText="Transaction Date"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy}" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Party"
                                            HeaderStyle-Width="240px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="ReceiptRoute" UniqueName="ReceiptRoute" HeaderText="Receipt Route"
                                            HeaderStyle-Width="85px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Instrumentno" UniqueName="Instrumentno" HeaderText="Instrument No."
                                            HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="InstrumentDate" UniqueName="InstrumentDate" HeaderText="Instrument Date"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" ReadOnly="true"
                                            DataType="System.String" HeaderStyle-Font-Italic="true" DataFormatString="{0:dd-MM-yyyy}" />
                                        <telerik:GridBoundColumn DataField="DebitAmount" UniqueName="DebitAmount" HeaderText="Debit"
                                            HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="CreditAmount" UniqueName="CreditAmount" HeaderText="Credit"
                                            HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" />

                                        <telerik:GridDateTimeColumn DataField="BankDate" UniqueName="BankDate"
                                            HeaderText="Bank Date" HeaderStyle-Width="115px" DataType="System.DateTime"
                                            DataFormatString="{0:dd-MM-yyyy}" />
                                        <telerik:GridBoundColumn DataField="Day" UniqueName="Day"
                                            HeaderText="Day" DataType="System.String" HeaderStyle-Width="0px"
                                            HeaderStyle-Font-Italic="true" Visible="true" />
                                        <telerik:GridBoundColumn DataField="Month" UniqueName="Month"
                                            HeaderText="Month" DataType="System.String" HeaderStyle-Width="0px"
                                            HeaderStyle-Font-Italic="true" Visible="true" />
                                        <telerik:GridBoundColumn DataField="Year" UniqueName="Year"
                                            HeaderText="Year" DataType="System.String" HeaderStyle-Width="0px"
                                            HeaderStyle-Font-Italic="true" Visible="true" />
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            HeaderStyle-Width="225px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org.Lang.)"
                                            HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Reconcilled" HeaderText="Reconciled" Visible="false"
                                            DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"
                                            HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Bank" UniqueName="Bank"
                                            HeaderText="Bank" DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" Visible="false" />

                                    </Columns>
                                </MasterTableView>
                                <ClientSettings AllowKeyboardNavigation="true">
                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                        UseStaticHeaders="true" />
                                    <KeyboardNavigationSettings FocusKey="G" />
                                </ClientSettings>
                                <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlremark" runat="server">
                    <table class="PanelTable_1" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpFromDate" runat="server"
                                    SkinID="Finance_DTP" TabIndex="25">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Finance_DTP" TabIndex="26">
                                </telerik:RadDatePicker>
                            </td>

                            <td colspan="2">
                                <asp:Label ID="Label4" runat="server" Text="Closing Bal As per Bank:"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblBankBalance" runat="server" Text="XXXXX" Style="font-weight: bold;"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="Label5" runat="server" Text="Closing Bal As per Books:"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblBookBalance" runat="server" Text="XXXXX" Style="font-weight: bold;"></asp:Label>
                            </td>
                            <td colspan="2">
                                <asp:Button ID="btnBankDetails" runat="server" Text="Set Bank Balance" OnClick="btnBankDetails_Click" TabIndex="27" CssClass="btn_TurGreen" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRemark" runat="server" Text="Remarks"></asp:Label>
                            </td>
                            <td colspan="7">
                                <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="Finance_Text_Remark_SingleLine"
                                    AutoCompleteType="Disabled" TabIndex="28" Width="99%">
                                </telerik:RadTextBox>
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
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="25"></asp:LinkButton>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            TabIndex="26" AutoPostBack="true">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="29"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="28"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnAccountEffect" runat="server" Text="Account Effect" ToolTip="Click To View Transaction Account Effect"
                            OnClick="btnAccountEffect_Click" TabIndex="-1" CssClass="Operation_Button" Visible="false"
                            CommandName="SaveAndAuthorize1" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="29" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="30" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="31" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="32" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="33" />
                        <%--<asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Authorize" CssClass="Operation_Button"
                            Width="87px" CommandName="SaveAndAuthorize" ValidationGroup="SavingValidation"
                            OnClick="btnSaveAndAuthorize_Click" TabIndex="26" Visible="false" />--%>
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="34" OnClick="btnLanguage_Click" />
                        <asp:HiddenField ID="dtpOperationalDate" runat="server" />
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
        <%-----------------------------tooltip------------------------------------%>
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
            </table>
        </telerik:RadToolTip>
        <%------------------tooltip end here----------------------------%>
        <telerik:RadToolTip ID="tltpAccountEffect" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="341px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label8" runat="server" Text="Account Transaction Effect:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 34em"></asp:Label>
            <br />
            <telerik:RadGrid ID="grdAccountEffect" runat="server" AutoGenerateColumns="false" SkinID="Finance_Grid_Without_Height"
                OnItemCreated="grdAccountEffect_ItemCreated"
                TabIndex="-1" AllowMultiRowEdit="true">
                <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Account Effect">
                    <Excel FileExtension="xls" />
                    <Pdf PageTitle="Report" Title="Report" />
                </ExportSettings>
                <MasterTableView CommandItemDisplay="None">
                    <CommandItemTemplate>
                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                            runat="server" />
                    </CommandItemTemplate>
                    <Columns>
                        <telerik:GridBoundColumn DataField="Type" UniqueName="Type" HeaderText="Type" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="RefDocNumber" UniqueName="RefDocNumber" HeaderText="Transaction No." ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="PostingDate" DataFormatString="{0:dd-MM-yyyy}" UniqueName="PostingDate" HeaderText="Transaction Date" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Account Code" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Account" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="TransactionExchangeRate" UniqueName="TransactionExchangeRate" HeaderText="Exchange Rate"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Debit/Credit" UniqueName="Debit/Credit" HeaderText="Debit/Credit"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="LocalAmount" UniqueName="LocalAmount" HeaderText="Amount in Local "
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfModuleID" runat="server" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvTransactionNumber" runat="server" ControlToValidate="txtTransactionNumber"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvTransactionDate" runat="server" ControlToValidate="dtpTransactionDate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
