<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_TVoucher.aspx.cs"
    Inherits="DentaSoft.Finance.pg_fi_acc_TVoucher" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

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
            function Open_TInvoiceReceiptBulk() {
                var oWnd = radopen("../Account/pg_rm_acc_TInvoiceReceiptBulk.aspx", "RadWindow1");
                oWnd.Center();
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTVoucher" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPartyID" UpdatePanelRenderMode="Inline" />
                       <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPartyID" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdJournalVoucherDetailInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPartyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpVoucherdate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnDelete" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPartyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnVoucherNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtVoucherno">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnVoucherNo1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtVoucherno1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfVoucherNo1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVoucherno1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnVoucherNo1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfVoucherNo1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVoucherno1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblVoucherNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblVoucherNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblVoucherNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbVoucherType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnCopyFrom">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJournalVoucherDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCopyFrom" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnViewErrorDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpImportErrorDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUploadErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpImportErrorDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpImportErrorDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUploadErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="VOUCHER" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlVoucherInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblVoucherType" runat="server" Text="Voucher type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbVoucherType" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbVoucherType_SelectedIndexChanged" TabIndex="1">
                                </telerik:RadComboBox>
                                <asp:HiddenField ID="hdfRequiredBankInstrumentInfo" runat="server" />
                                <asp:HiddenField ID="hdfOnlyBankandCashAC" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                    AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged" AutoCompleteType="Disabled"
                                    TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnit_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblNumberingType" runat="server" Text="Numbering system" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbNumberingType" runat="server" HighlightTemplatedItems="true"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged"
                                    TabIndex="3">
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
                                <telerik:RadTextBox ID="txtNumberingType" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                                <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblVoucherNo" runat="server" Text=" Voucher no." SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtVoucherno" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="false" OnTextChanged="txtVoucherno_TextChanged" TabIndex="4">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfVoucherNo" runat="server" />
                                <asp:HiddenField ID="hdfDocumentProcessID" runat="server" />
                                <asp:HiddenField ID="hdfSourceEntry" runat="server" />
                                <asp:ImageButton ID="imgbtnVoucherNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnVoucherNo_Click" TabIndex="-1" />
                            </td>
                            <td>
                                <asp:Label ID="lblVoucherdate" runat="server" Text="Voucher date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpVoucherdate" runat="server" SkinID="Pages_DTP" TabIndex="5" OnSelectedDateChanged="dtpVoucherdate_SelectedDateChanged" AutoPostBack="true">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Reference entry no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" TabIndex="6">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblReferenceEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpReferenceEntryDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="7">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblParticulars" runat="server" Text="Particulars"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtParticulars" runat="server" SkinID="Pages_Text_Remark"
                                    AutoCompleteType="Disabled" TabIndex="8">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%---------------------------section 2-----------------------------%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label2" runat="server" Text="Copy From" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlCopyFrom" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD4"></td>
                            <td class="TD4"></td>
                            <td class="TD4"></td>
                            <td class="TD4"></td>
                            <td class="TD4"></td>
                            <td class="TD4"></td>
                            <td class="TD4"></td>
                            <td class="TD4"></td>

                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="lblVoucher1" runat="server" Text="Reference Voucher no." SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtVoucherno1" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtVoucherno1_TextChanged" TabIndex="4">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfVoucherNo1" runat="server" />
                                <asp:HiddenField ID="hdfReferenceID" runat="server" />
                                <asp:ImageButton ID="imgbtnVoucherNo1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnVoucherNo1_Click" TabIndex="-1" />
                            </td>
                            <td>
                                <asp:Button ID="btnCopyFrom" runat="server" Text="Copy from" CssClass="btn_TurGreen" ValidationGroup="CopyFromValidation"
                                    OnClick="btnCopyFrom_Click" />
                            </td>


                        </tr>


                    </table>
                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label6" runat="server" Text="Excel Import" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD4"></td>
                        <td class="TD4"></td>
                        <td class="TD4"></td>
                        <td class="TD4"></td>
                        <td class="TD4"></td>
                        <td class="TD4"></td>
                        <td class="TD4"></td>
                        <td class="TD4"></td>

                    </tr>
                    <tr>

                        <asp:Label ID="Label7" runat="server" Text="Note : Excel Import is available only for Party Nature - Customer, Category - Customer Invoice.Before attach File add Bank Details in grid then proceed to excel import.Download Sample file format from the below given link."
                            Style="font-weight: bold; color: red;"
                            CssClass="SectionHeaderLabel"></asp:Label>
                        <td>
                            <asp:HyperLink ID="lnkbtnDownloadFileFormat" runat="server" SkinID="NoSkin" Font-Bold="true"
                                Text="Download File Format" NavigateUrl="~/Import File/CustomerReceipt.xlsx">
                            </asp:HyperLink>
                        </td>
                        <td colspan="2">
                            <asp:FileUpload ID="fuBtnUpload" runat="server" />
                        </td>
                        <td>
                            <asp:Button ID="btnAttached" runat="server" Text="Attach" CssClass="btn_TurGreen" OnClick="btnAttached_Click" ValidationGroup="SavingValidation" />
                        </td>

                        <td colspan="2">
                            <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail" OnClick="lnkbtnViewErrorDetails_Click"
                                Font-Bold="true">

                            </asp:LinkButton>
                        </td>
                    </tr>
                </table>
            </div>
        </div>

        <telerik:RadToolTip ID="tltpImportErrorDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblHeader" runat="server" SkinID="lblMessage" Text="File upload error details"></asp:Label>
                        <asp:Label ID="lblCount" runat="server" SkinID="lblMessage" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdUploadErrorDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="25px">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="None"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Account Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdJournalVoucherDetailInformation" EnableHeaderContextMenu="true"
                                runat="server" SkinID="Pages_Grid" OnPreRender="grdJournalVoucherDetailInformation_PreRender"
                                OnNeedDataSource="grdJournalVoucherDetailInformation_NeedDataSource" OnItemCreated="grdJournalVoucherDetailInformation_ItemCreated"
                                OnItemDataBound="grdJournalVoucherDetailInformation_ItemDataBound" OnItemCommand="grdJournalVoucherDetailInformation_ItemCommand"
                                Height="200px">
                                <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <table id="tblCommandItem" runat="server">
                                            <tr>
                                                <td>
                                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                </td>
                                                <td>
                                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                        onkeydown="AddNewRow(grdAccountDefinationInformation)" TabIndex="3">
                                                    </asp:LinkButton>
                                                </td>
                                                <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="lblFixedColumnText" Text="Selected Account : " runat="server" Font-Bold="true"
                                                    SkinID="NoSkin"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" DataType="System.Boolean"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                            InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" DataType="System.Boolean"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                        <telerik:GridNumericColumn DataField="JournalVoucherDetailID" UniqueName="JournalVoucherDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="JournalVoucherID" UniqueName="JournalVoucherID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />


                                        <telerik:GridDropDownColumn DataField="PartyNature" UniqueName="PartyNature"
                                            HeaderText="Party Nature" DataType="System.String" HeaderStyle-Width="95px"
                                            DataSourceID="dsPartyNatureID" ListTextField="Description_Display" ListValueField="SoftwareSubComponentID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridDropDownColumn DataField="ReceiptCategory" UniqueName="ReceiptCategory"
                                            HeaderText="Category" DataType="System.String" HeaderStyle-Width="175px"
                                            DataSourceID="dsReceiptCategory" ListTextField="description" ListValueField="SoftwareSubComponentID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID#"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" UniqueName="GeneralLedgerAccountCode"
                                            HeaderText="Account Code" HeaderStyle-Width="92px" DataType="System.String"
                                            HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount"
                                            HeaderText="Account" HeaderStyle-Width="160px" DataType="System.String" HeaderStyle-Font-Italic="true" />


                                        <telerik:GridNumericColumn DataField="PartyID" Visible="false" DataType="System.Int32"
                                            UniqueName="PartyID">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridTemplateColumn UniqueName="InvoiceNo" HeaderStyle-Width="112px" HeaderText="Invoice No." DataField="InvoiceNo"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblInvoiceNo" Text='<%# Eval("RefDocNo")%>'></asp:Label>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <telerik:RadComboBox ID="cmbInvoiceNo" runat="server" SkinID="Pages_Combo" DropDownWidth="300"
                                                    OnSelectedIndexChanged="cmbInvoiceNo_SelectedIndexChanged" AutoPostBack="true" Filter="Contains"
                                                    MarkFirstMatch="true" AllowCustomText="true">
                                                </telerik:RadComboBox>
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="RefDocSoftwareSubComponentID" UniqueName="RefDocSoftwareSubComponentID" Visible="false"
                                            DataType="System.Int32" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            DataType="System.Int32" Visible="false" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Invoice No."
                                            HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" DataType="System.String" Visible="false" />

                                        <telerik:GridBoundColumn DataField="SupplierInvNo1" UniqueName="SupplierInvNo1" HeaderText="Supplier Inv. No."
                                            DataType="System.String" HeaderStyle-Width="98px" MaxLength="20" />

                                        <telerik:GridDateTimeColumn DataField="SupplierInvDate1" UniqueName="SupplierInvDate1" DataType="System.DateTime"
                                            HeaderStyle-Width="103px" HeaderText="Supplier Inv. Date" PickerType="DatePicker" DataFormatString="{0:dd-MM-yyyy}" />


                                        <telerik:GridBoundColumn DataField="SupplierInvNo" UniqueName="SupplierInvNo" HeaderText="Ref. No."
                                            DataType="System.String" HeaderStyle-Width="75px" MaxLength="20" />

                                        <telerik:GridDateTimeColumn DataField="SupplierInvDate" UniqueName="SupplierInvDate" DataType="System.DateTime"
                                            HeaderStyle-Width="95px" HeaderText="Ref. No. Date" PickerType="DatePicker" DataFormatString="{0:dd-MM-yyyy}" />

                                        <telerik:GridNumericColumn DataField="RefDocAmount" UniqueName="RefDocAmount" HeaderText="RefDocAmount"
                                            DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" DataFormatString="{0:#####0.00}" Visible="false" />

                                        <telerik:GridNumericColumn DataField="RefDocBalanceAmount" UniqueName="RefDocBalanceAmount" HeaderText="RefDocBalanceAmount"
                                            DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" DataFormatString="{0:#####0.00}" Visible="false" />

                                        <telerik:GridDropDownColumn DataField="DebitCreditID" UniqueName="DebitCreditID#"
                                            HeaderText="Dr/Cr" HeaderStyle-Width="65px" DataType="System.Byte"
                                            ListTextField="Description" ListValueField="CreditDebitID" DataSourceID="dsCreditDebitID"
                                            HeaderStyle-Font-Bold="true">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID#" HeaderText="Currency"
                                            HeaderStyle-Width="150px" DataType="System.Byte" ListTextField="Description"
                                            ListValueField="CurrencyID" DataSourceID="dsCurrencyID" HeaderStyle-Font-Bold="true">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="95px" HeaderStyle-Font-Bold="true" Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount#" HeaderText="Amount"
                                            DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" DataFormatString="{0:#####0.00}" />
                                        <telerik:GridNumericColumn DataField="ExchangeRate" UniqueName="ExchangeRate#" HeaderText="Ex. Rate"
                                            DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" DataFormatString="{0:#####0.0000}"
                                            HeaderStyle-Width="65px" DefaultInsertValue="0" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="BaseAmount" UniqueName="BaseAmount" HeaderText="Base Amount" DataFormatString="{0:#####0.00}"
                                            ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="90px"
                                            HeaderStyle-Font-Italic="true" DataType="System.Decimal" />
                                        <telerik:GridDropDownColumn DataField="PaymentModeID" UniqueName="PaymentModeID"
                                            HeaderText="Payment Mode" HeaderStyle-Width="150px" DataType="System.Byte" ListTextField="Description"
                                            ListValueField="PaymentModeID" DataSourceID="dsPaymentModeID" HeaderStyle-Font-Bold="true">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="PaymentMode" UniqueName="PaymentMode" HeaderText="PaymentMode"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="InstrumentNumber" UniqueName="InstrumentNumber"
                                            HeaderText="Instr. No" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDateTimeColumn DataField="InstrumentDate" UniqueName="InstrumentDate"
                                            DataType="System.DateTime" HeaderText="Instr. Date" HeaderStyle-Width="120px"
                                            HeaderStyle-Font-Bold="true" DataFormatString="{0:dd-MM-yyyy}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridBoundColumn DataField="MICRno" UniqueName="MICRNo" HeaderText="MICRNo"
                                            HeaderStyle-Width="200px" DataType="System.String" HeaderStyle-Font-Bold="true"
                                            Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="bankname" UniqueName="bankname" HeaderText="Name of Bank"
                                            HeaderStyle-Width="200px" DataType="System.String" />

                                        <telerik:GridDateTimeColumn DataField="BankDate" UniqueName="BankDate"
                                            DataType="System.DateTime" HeaderText="Bank Date" HeaderStyle-Width="120px"
                                            HeaderStyle-Font-Bold="true" DataFormatString="{0:dd-MM-yyyy}">
                                        </telerik:GridDateTimeColumn>

                                        <telerik:GridCheckBoxColumn UniqueName="IsPDC" DataField="IsPDC" HeaderText="Is PDC"
                                            HeaderStyle-Width="48px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.Boolean">
                                        </telerik:GridCheckBoxColumn>

                                        <telerik:GridTemplateColumn UniqueName="CostCenter" HeaderStyle-Width="72px" HeaderText="Cost Center"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                            <EditItemTemplate>
                                                <asp:LinkButton ID="lnkbtnCostCenterDetail" runat="server" Text="..." OnClick="lnkbtnCostCenterDetail_Click"></asp:LinkButton>
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark1"
                                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="Hidden_Amount" UniqueName="Hidden_Amount" HeaderText="Hidden_Amount"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.Decimal" Visible="false">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn DataField="Hidden_BaseAmount" UniqueName="Hidden_BaseAmount"
                                            HeaderText="Hidden_BaseAmount" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" Visible="false">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="SupplierInvNo_Old" UniqueName="SupplierInvNo_Old" HeaderText="SupplierInvNo_Old"
                                            DataType="System.String" HeaderStyle-Width="100px" Visible="false" />

                                        <telerik:GridDateTimeColumn DataField="RefDocDate1" UniqueName="RefDocDate1" HeaderText="RefDocDate1"
                                            DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" Visible="false">
                                        </telerik:GridDateTimeColumn>
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="false" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="Label4" runat="server" Text="Note: As per accounting system Labguru will accept any figure upto 2 decimals only and for Exchange Rate it can be upto 4 Decimals." Style="font: bold; color: red; font-size: 15px;"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlDisplayAmount" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblDebitBaseAmount" runat="server" Text="Debit amount"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDebitBaseamount" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCreditBaseAmount" runat="server" Text="Credit amount"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCreditbaseamount" runat="server" SkinID="Pages_Text_ReadOnly_Mid"
                                    AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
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
                    <asp:Label ID="Label5" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <%--    <td style="width: 16.66%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                    TabIndex="46" CssClass="Operation_Button"></asp:LinkButton>
                            </td>--%>
                            <%-- <td style="width: 16.66%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Upload Documents"
                                    CssClass="Operation_Button" TabIndex="46"></asp:LinkButton>
                            </td>
                            <td style="width: 16.66%">
                                <asp:LinkButton ID="lnkbtnCostCenterDetail" runat="server" Text="Define Cost Center"
                                    TabIndex="47" CssClass="Operation_Button" OnClick="lnkbtnCostCenterDetail_Click"></asp:LinkButton>
                            </td>--%>
                            <td style="width: 16.66%">
                                <asp:LinkButton ID="lnkbtnCustomerAdvance" runat="server" Text="Customer Advance Receipt"
                                    TabIndex="48" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td style="width: 16.66%">
                                <asp:LinkButton ID="lnkbtnCustomerDebitCreditNote" runat="server" Text="Customer Debit Credit Note"
                                    TabIndex="49" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td style="width: 16.66%">
                                <asp:LinkButton ID="lnkbtnCustomerAdjustmentVoucher" runat="server" Text="Customer Adjustment Voucher"
                                    TabIndex="50" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <%--<td style="width: 16.66%">
                                <asp:LinkButton ID="lnkbtnSMCollection" runat="server" Text="S.M. Collection" OnClick="lnkbtnSMCollection_Click"
                                    TabIndex="51" CssClass="Operation_Button"></asp:LinkButton>
                            </td>--%>

                            <td style="width: 16.66%">
                                <asp:LinkButton ID="lnkbtnVoucher" runat="server" Text="Invoice Receipt Bulk" TabIndex="52" CssClass="Operation_Button" OnClick="lnkbtnVoucher_Click"></asp:LinkButton>
                            </td>

                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>




        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="16"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="17">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="18"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="19"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnAccountEffect" runat="server" Text="Account Effect" ToolTip="Click To View Transaction Account Effect"
                            OnClick="btnAccountEffect_Click" TabIndex="-1" CssClass="Operation_Button" Visible="false"
                            CommandName="SaveAndAuthorize1" />
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" OnClick="btnPrint_Click" CommandName="Print"
                            TabIndex="-1" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="10" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="11" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" TabIndex="12" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="13" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="14" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="15" />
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
        <telerik:RadToolTip ID="tltpAccountEffect" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="400px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label3" runat="server" Text="Account Transaction Effect:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 34em"></asp:Label>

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
                <tr>
                    <td colspan="8">
                        <telerik:RadGrid ID="grdAccountEffect" runat="server" AutoGenerateColumns="false" SkinID="Pages_Grid_Without_Height_AutoResizeFalse"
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
                    </td>

                </tr>
                <tr>

                    <td colspan="2">
                        <asp:Label ID="Label12" runat="server" Text="Total Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdTotalDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label13" runat="server" Text="Total Credit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>


                    <td>
                        <asp:Label ID="txtgrdTotalCreditAmount" runat="server" ReadOnly="true"
                            Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                </tr>
                <tr>

                    <td colspan="8">
                        <hr />
                        <asp:Label ID="Label14" runat="server" Text="Cost Center Effect:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 34em"></asp:Label>
                        <br />
                        <br />
                        <telerik:RadGrid ID="grdCostCenterEffect" runat="server" AutoGenerateColumns="false" SkinID="Pages_Grid_Without_Height_AutoResizeFalse"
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
                                    <telerik:GridBoundColumn DataField="PostingDate" DataFormatString="{0:dd-MM-yyyy}" UniqueName="PostingDate" HeaderText="Transaction Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="80px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Cost Center" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="130px" HeaderStyle-Font-Italic="true" />
                                    <%-- <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />--%>

                                    <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount" HeaderText="Account" ReadOnly="true"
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
                    </td>
                </tr>
                <tr>

                    <td colspan="2">
                        <asp:Label ID="Label15" runat="server" Text="Total Cost Center Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdCostCenterDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label17" runat="server" Text="Total Cost Center Credit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>


                    <td>
                        <asp:Label ID="txtgrdCostCenterCreditAmount" runat="server" ReadOnly="true"
                            Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>

                </tr>
                <tr>
                    <td colspan="8">
                        <hr />
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfModuleID" runat="server" />
        <asp:SqlDataSource ID="dsCurrencyID" runat="server" OnInit="dsCurrencyID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsPartyNatureID" runat="server" OnInit="dsPartyNatureID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsReceiptCategory" runat="server" OnInit="dsReceiptCategory_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsPaymentModeID" runat="server" OnInit="dsPaymentModeID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsCreditDebitID" runat="server" OnInit="dsCreditDebitID_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfPartyID" runat="server" />
        <asp:HiddenField ID="hdfGeneralLedgerAccountID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="Move, Close"
            DestroyOnClose="true" Modal="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvVoucherType" runat="server" ControlToValidate="cmbVoucherType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvVoucherno" runat="server" ControlToValidate="txtVoucherno"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvVoucherdate" runat="server" ControlToValidate="dtpVoucherdate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvReferenceEntryDate" runat="server" ControlToValidate="dtpReferenceEntryDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>
