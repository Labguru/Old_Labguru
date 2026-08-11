<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rm_acc_TDirectSalesReturn.aspx.cs"
    Inherits="DentaSoft.Account.pg_rm_acc_TDirectSalesReturn" Theme="MetaCubeSkin"
    StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

   <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script type="text/javascript">

        function Open_CommonAddressDetailWindow(varInfoType, varSSCID, varClassID, ModuleID, ModuleReferenceID, SerialNo, CustomerType, varClassCode, varDescription) {
            var oWnd = radopen("../General/pg_MClassDetailInformation.aspx?InfoType=" + varInfoType + "&SSCID=" + varSSCID + "&ClassID=" + varClassID + "&ModuleID=" + ModuleID + "&ModuleReferenceID=" + ModuleReferenceID + "&SerialNo=" + SerialNo + "&Type= " + CustomerType + "&Code= " + varClassCode + "&Description= " + varDescription, "RadWindow1");
        }
      
    </script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmTDirectSaleReturn" runat="server" defaultbutton="btnrdwinclose">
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
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDeleteAll">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdDirectSaleReturn" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnUndeleteAll">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdDirectSaleReturn" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="ComponentSearch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbCreditNoteNumSystem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbCreditNoteNumSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCreditNoteNumSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbInvoice_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbInvoice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbInvoice_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbInvoice">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbInvoice_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbInvoice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnInvoiceNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtInvoiceNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOrganizationUnitID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentRoute" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentMode" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtInstrumentDate" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnitCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOrganizationUnitID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfOUCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblOrganizationUnit" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentRoute" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentMode" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtInstrumentDate" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="txtWareHouseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfStockIsManagedInSubDivision" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentRoute" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentMode" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtInstrumentDate" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWareHouseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouseCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfStockIsManagedInSubDivision" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfWarehouseCalendarStartingDate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblWareHouse" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentRoute" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentMode" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtInstrumentDate" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCompanyCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCompany" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCompanyID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbCurrency" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfLocalCurrencyID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtExchangeRate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblInvoiceNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCompanyCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCompany" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCompanyID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbCurrency" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfLocalCurrencyID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtExchangeRate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblInvoiceNumber" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbNumberingSystem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveFrom" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfEffectiveTo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingSystem" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblInvoiceNumber" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesOrganizationCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesOrganizationCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSalesOrganizationID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesOrganization" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDistributionChannelCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfDistributionChannelID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDistributionChannel" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalesOrganization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnSalesOrganization" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesOrganizationCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSalesOrganizationID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesOrganization" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDistributionChannelCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfDistributionChannelID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDistributionChannel" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDistributionChannelCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDistributionChannelCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfDistributionChannelID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDistributionChannel" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDistributionChannel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnDistributionChannel" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDistributionChannelCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfDistributionChannelID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtDistributionChannel" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbStatus">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlReversalInfo" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSaleTypeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCostAsBenchMark" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPriceListAsBenchMark" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfParentPriceListID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPricelist" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSaleTypeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnSaleTypeCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSaleTypeDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSaleTypeID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCostAsBenchMark" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPriceListAsBenchMark" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfParentPriceListID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPricelist" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalesSalesPerson">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesSalesPersonCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesSalesPerson" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSalesSalesPersonID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesSalesPersonCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesSalesPersonCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesSalesPerson" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSalesSalesPersonID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalesReturnSalesPerson">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesReturnSalesPersonCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesReturnSalesPerson" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSalesReturnSalesPersonID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesSalesPersonCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesSalesPersonCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesSalesPerson" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSalesSalesPersonID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesReturnSalesPersonCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesReturnSalesPersonCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesReturnSalesPerson" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSalesReturnSalesPersonID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalesReturnSalesPerson">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnSalesReturnSalesPerson" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesReturnSalesPersonCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesReturnSalesPerson" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSalesReturnSalesPersonID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtGroupTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCDDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfGroupTCDID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnGroupTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnGroupTCD" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCDDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfGroupTCDID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPricelist">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelistDesc" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPricelist" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPricelist">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnPricelist" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelistDesc" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPricelist" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerBranch" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerBranchDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerBranchID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />

                     <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbCurrency" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfGroupTCDID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCDDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPriceListID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelistDesc" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtContactPerson" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCustomerCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerBranch" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerBranchDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerBranchID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />

                     <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbCurrency" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfGroupTCDID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCD" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtGroupTCDDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPriceListID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelist" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPricelistDesc" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtContactPerson" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerBranch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerBranch" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerBranchDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerBranchID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerBranch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCustomerBranch" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerBranch" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerBranchDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerBranchID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAddress">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbAddress" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="btnAddressDetail" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbCurrency">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbCurrency" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtExchangeRate" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfBankID" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCashID " />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtBankCashCode" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtBankCashDescription" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                    <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReversalNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnReversalNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleReturnInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReferenceDocument" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCreditNoteDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdDirectSaleReturn">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdInvoiceTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnCalculateTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOtherGroupTCDCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lnkbtnOtherTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDAmount" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOtherGroupTCD">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnOtherGroupTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOtherGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lnkbtnOtherTCD" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOtherGroupTCDAmount" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGeneratePenalty">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDirectSaleNumber">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDirectSaleNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDirectSaleID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDirectSaleReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDirectSaleTypeSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDirectSaleDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbPaymentRoute">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentRoute" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentMode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtInstrumentNumber" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtInstrumentDate" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="lblInstrumentNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblInstrumentDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbPaymentMode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentRoute" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbPaymentMode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtInstrumentNumber" UpdatePanelRenderMode="Inline" />
                    <%--<telerik:AjaxUpdatedControl ControlID="txtInstrumentDate" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="lblInstrumentNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblInstrumentDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankDate" UpdatePanelRenderMode="Inline" />
                   <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtBankCashCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnBankCashCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtBankCashDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCashID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbRoundingOffTo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtNetAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtAdjustmentAmount" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlUnDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlDeleteAll" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDirectSaleDetailInformation" UpdatePanelRenderMode="Inline" />
                   <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbPenaltyType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPenaltySalesPersonID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPenaltySalesPersonCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPenaltySalesPersonID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPenaltySalesPersonCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPenaltySalesPersonID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbCustomerType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPenaltySalesPersonCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerBranch" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerBranchDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerBranchID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnAddressDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerName">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerName">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetPaymentAmount">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlVoucherInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTCDInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="CASH SALE RETURN" CssClass="Screen_HeaderInformation"
                    SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Finance_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="-1"></asp:LinkButton>
                    <%--<telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true" DataType="System.Int32"
                        TabIndex="-1">
                    </telerik:RadNumericTextBox>
                    --%>
                    <telerik:RadTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        TabIndex="-1" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                        Width="50px" TabIndex="-1"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="-1"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go"
                        CssClass="Operation_Button" CommandName="GoToRecord" TabIndex="-1"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton_Top" runat="server">
                    <telerik:RadComboBox SkinID="Finance_Combo_Without_Width" EnableEmbeddedSkins="false"
                        ID="cmbInvoice_Top" TabIndex="-1" runat="server" OnSelectedIndexChanged="cmbInvoice_Top_SelectedIndexChanged"
                        AutoPostBack="true">
                    </telerik:RadComboBox>
                    <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" SkinID="Finance_Operation_Button" OnClick="btnPrint_Click" CommandName="Print"
                        TabIndex="-1" />
                    <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                        Width="45px" SkinID="Finance_Operation_Button" ValidationGroup="SavingValidation"
                        OnClick="btnSave_Click" CommandName="Save" TabIndex="-1" />
                    <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" SkinID="Finance_Operation_Button" CommandName="Search" OnClick="btnSearch_Click"
                        TabIndex="-1" />
                    <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" SkinID="Finance_Operation_Button" OnClick="btnClear_Click" CommandName="Clear"
                        TabIndex="-1" />
                    <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="Finance_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                        TabIndex="-1" />
                    <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" SkinID="Finance_Operation_Button" CommandName="SaveAndAuthorize"
                        ValidationGroup="SavingValidation" OnClick="btnSaveAndAuthorize_Click" TabIndex="-1" />
                    <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="-1" OnClick="btnLanguage_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlDirectSaleReturnInformation" runat="server">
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
                            <asp:Label ID="lblCompanyCode" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCompanyCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="true" TabIndex="1" OnTextChanged="txtCompanyCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCompanyCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCompanyCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCompany" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCompanyID" runat="server" />
                            <asp:HiddenField ID="hdfLocalCurrencyID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblNumberingSystem" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbNumberingSystem" runat="server"
                                AutoPostBack="true" HighlightTemplatedItems="true" EnableLoadOnDemand="false "
                                OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged" TabIndex="2">
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                    Visible="false"></asp:Label>
                                                <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                            <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                            <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNumberingSystem" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfNumberingSystemID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOrganizationUnit" runat="server" Text="Org. unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOrganizationUnitCode" SkinID="Finance_Text_Mid" runat="server"
                                AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtOrganizationUnit_TextChanged"
                                TabIndex="3">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnOrganizationUnitCode_click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblWareHouse" runat="server" Text="Warehouse"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtWareHouseCode" SkinID="Finance_Text_Mid" runat="server"
                                AutoPostBack="true" AutoCompleteType="Disabled" OnTextChanged="txtWareHouseCode_TextChanged"
                                TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnWareHouseCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnWareHouseCode_click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtWareHouse" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfWarehouseID" runat="server" />
                            <asp:HiddenField ID="hdfStockIsManagedInSubDivision" runat="server" />
                            <asp:HiddenField ID="hdfWarehouseCalendarStartingDate" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSalesOrganizationCode" runat="server" Text="Sales organization"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalesOrganizationCode" AutoPostBack="true" runat="server"
                                SkinID="Finance_Text_Mid" OnTextChanged="txtSalesOrganizationCode_TextChanged"
                                TabIndex="5">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalesOrganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesOrganization_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfSalesOrganizationID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesOrganization" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDistributionChannelCode" runat="server" Text="Dist. channel" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtDistributionChannelCode" AutoPostBack="true"
                                runat="server" OnTextChanged="txtDistributionChannelCode_TextChanged" TabIndex="6">
                            </telerik:RadTextBox>&nbsp;
                            <asp:ImageButton ID="imgbtnDistributionChannel" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDistributionChannel_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfDistributionChannelID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDistributionChannel" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblInvoiceNumber" runat="server" Text="Invoice no." SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtInvoiceNumber" runat="server" SkinID="Finance_Text_Mid"
                                TabIndex="7">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnInvoiceNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnInvoiceNumber_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfInvoiceNumber" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblInvoiceDate" runat="server" Text="Invoice date" SkinID="RequiredField"></asp:Label>
                        </td>
                       <%-- <td class="calendar">
                            <asp:TextBox ID="txtInvoiceDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="8" />
                            <asp:Calendar ID="calInvoiceDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calInvoiceDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceInvoiceDate" runat="server" TargetControlID="txtInvoiceDate"
                                PopupControlID="calInvoiceDate" BehaviorID="InvoiceDate" />
                        </td>--%>
                            <td>
                            <telerik:RadDatePicker ID="dtpInvoiceDate" runat="server" SkinID="Finance_DTP" TabIndex="8">
                            </telerik:RadDatePicker>
                            </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Finance_Combo" AutoPostBack="True"
                                OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged" TabIndex="9">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Ref. entry no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="Finance_Text_Mid"
                                TabIndex="10">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td class="calendar">
                            <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="11" />
                            <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                PopupControlID="calEntryDate" BehaviorID="EntryDate" />
                        </td>--%>
                            <td>
                            <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_DTP" TabIndex="7">
                            </telerik:RadDatePicker>
                            </td>
                        <td>
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtRemark" runat="server" TabIndex="12" SkinID="Finance_Text_Remark_SingleLine"
                                Width="93%">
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
                <asp:Label ID="lblSectionHeader1" runat="server" Text="Reference Document Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlReferenceDocument" runat="server">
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
                            <asp:Label ID="lblDirectSaleNumber" runat="server" Text="Cash sale no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDirectSaleNumber" runat="server" SkinID="Finance_Text_Mid"
                                TabIndex="13" AutoPostBack="true" OnTextChanged="txtDirectSaleNumber_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDirectSaleNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnDirectSaleNumber_Click" />
                            <asp:HiddenField ID="hdfDirectSaleID" runat="server" />
                            <asp:HiddenField ID="hdfDirectSaleReferenceID" runat="server" />
                            <asp:HiddenField ID="hdfDirectSaleTypeSoftwareSubComponentID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblDirectSaleDate" runat="server" Text="Cash sale dt."></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDirectSaleDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                ReadOnly="true" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" Class="Button" ValidationGroup="GetDetailValidation"
                                OnClick="btnGetDetail_Click" TabIndex="15" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSalesInformation" runat="server" Text="Sales Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlSalesInformation" runat="server">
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
                            <asp:Label ID="lblSaleType" runat="server" Text="Sale type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSaleTypeCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="True" OnTextChanged="txtSaleTypeCode_TextChanged" TabIndex="16">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnSaleTypeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSaleTypeCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSaleTypeDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSaleTypeID" runat="server" />
                            <asp:HiddenField ID="hdfCostAsBenchMark" runat="server" />
                            <asp:HiddenField ID="hdfPriceListAsBenchMark" runat="server" />
                            <asp:HiddenField ID="hdfParentPricelistID" runat="server" />
                            <asp:HiddenField ID="hdfPriceListID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblSalesSalesPersonID" runat="server" Text="Sale sales person"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalesSalesPersonCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="True" OnTextChanged="txtSalesSalesPersonCode_TextChanged" TabIndex="17">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalesSalesPerson" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesSalesPerson_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesSalesPerson" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSalesSalesPersonID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                        </td>
                        <td>
                            <asp:Label ID="lblSalesReturnSalesPerson" runat="server" Text="Sale return sales person"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalesReturnSalesPersonCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="True" OnTextChanged="txtSalesReturnSalesPersonCode_TextChanged"
                                TabIndex="17">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalesReturnSalesPerson" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalesReturnSalesPerson_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesReturnSalesPerson" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSalesReturnSalesPersonID" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Customer Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlCustomerInformation" runat="server">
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
                            <asp:Label ID="lblCustomerType" runat="server" Text="Customer type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCustomerType" runat="server" SkinID="Finance_Combo" AutoPostBack="True"
                                OnSelectedIndexChanged="cmbCustomerType_SelectedIndexChanged" TabIndex="18">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerCode" runat="server" AutoPostBack="True" OnTextChanged="txtCustomerCode_TextChanged"
                                SkinID="Finance_Text_Mid" TabIndex="19" ReadOnly="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomerCode_Click" Enabled="false" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblCustomerBranch" runat="server" Text="Cust. branch"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerBranch" runat="server" AutoPostBack="True" OnTextChanged="txtCustomerBranch_TextChanged"
                                SkinID="Finance_Text_Mid" TabIndex="20" ReadOnly="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCustomerBranch_Click" Enabled="false" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerBranchDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerBranchID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerName" runat="server" Text="Customer name"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtCustomerName" runat="server" SkinID="Finance_Text" TabIndex="21"
                                ReadOnly="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerName" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCustomerName_Click" />
                        </td>
                        <td>
                            <asp:Label ID="lblContactPerson" runat="server" Text="Contact person"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="Finance_Text" ID="txtContactPerson" runat="server" TabIndex="22">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerAddress" runat="server" Text="Address template"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                SkinID="Finance_Combo_Without_Width" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                Width="92%" TabIndex="23">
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
                                                <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'>
                                                </asp:HiddenField>
                                                <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'>
                                                </asp:HiddenField>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                            &nbsp;
                            <asp:Button ID="btnAddressDetail" Enabled="false" runat="server" Text=".." TabIndex="24"
                                CssClass="Button_Small" />
                        </td>
                        <td>
                            <asp:Label ID="lblContactNo" runat="server" Text="Contact no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtContactNo" runat="server" SkinID="Finance_Text_Mid" TabIndex="25"
                                ReadOnly="true">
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
                <asp:Label ID="Label3" runat="server" Text="Payment Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlPaymentInformation" runat="server">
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
                            <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Finance_Combo" HighlightTemplatedItems="true"
                                DropDownWidth="200px" TabIndex="26" AutoPostBack="true" OnSelectedIndexChanged="cmbCurrency_SelectedIndexChanged">
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td style="width: 100px; text-align: left;">
                                                <asp:Label ID="lblISOCodeCap" runat="server" Text="Code"></asp:Label>
                                            </td>
                                            <td style="width: 150px; text-align: left;">
                                                <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td style="width: 100px; text-align: left;">
                                                <asp:Label ID="lblISOCode" runat="server" Text='<%# Eval("ISOCode")%>'></asp:Label>
                                            </td>
                                            <td style="width: 150px; text-align: left;">
                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblExchangeRate" runat="server" Text="Exchange rate" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadNumericTextBox ID="txtExchangeRate" runat="server" SkinID="Finance_Text_Mid"
                                NumberFormat-DecimalDigits="4" TabIndex="27" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0" MaxValue="922337203685477.5807">
                            </telerik:RadNumericTextBox>--%>
                            <telerik:RadTextBox ID="txtExchangeRate" TabIndex="27" runat="server" SkinID="Finance_Text_Mid_ExchangeRate"
                                EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblGroupTCD" runat="server" Text="Group TCD"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtGroupTCD" runat="server" OnTextChanged="txtGroupTCD_TextChanged"
                                AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnGroupTCD" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnGroupTCD_Click" TabIndex="-1" Visible="false" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtGroupTCDDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfGroupTCDID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblPricelist" runat="server" Text="Default Pricelist"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPricelist" runat="server" SkinID="Finance_Text_Mid" AutoPostBack="True"
                                OnTextChanged="txtPricelist_TextChanged" TabIndex="29">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPricelist" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPricelist_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPricelistDesc" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPricelist" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader3" runat="server" Text="Item Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlDirectSaleDetailInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdDirectSaleReturn" runat="server" OnNeedDataSource="grdDirectSaleReturn_NeedDataSource"
                                OnPreRender="grdDirectSaleReturn_PreRender" OnItemDataBound="grdDirectSaleReturn_ItemDataBound"
                                OnItemCommand="grdDirectSaleReturn_ItemCommand" OnItemCreated="grdDirectSaleReturn_ItemCreated"
                                ClientSettings-Scrolling-SaveScrollPosition="false" AutoGenerateColumns="false"
                                AllowMultiRowSelection="true" SkinID="Finance_Grid_Without_Height" OnCustomAggregate="grdDirectSaleReturn_CustomAggregate"
                                Height="250px" ShowFooter="true">
                                <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                       <table id="tblCommandItem" runat="server" >
                                            <tr>
                                                <td>
                                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                </td>
                                                <td>
                                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                        onkeydown="AddNewRow(grdDirectSale)" TabIndex="32">
                                                    </asp:LinkButton>
                                                </td>
                                                <td>
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                    <asp:Label ID="lblFixedColumnText" Text="Selected Item: " runat="server" Font-Bold="true" SkinID="NoSkin"></asp:Label>                                                    
                                                </td>
                                                <td>
                                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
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
                                        <telerik:GridNumericColumn NumericType="Number" DataField="SerialNo" UniqueName="SerialNo"
                                            ReadOnly="true" HeaderText="Sr. No." HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.Int16" Visible="false">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn DataField="DirectSaleReturnDetailID" UniqueName="DirectSaleReturnDetailID"
                                            HeaderText="DirectSaleReturnDetailID" DataType="System.Int32" HeaderStyle-Width="100px"
                                            NumericType="Number" Visible="false" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="DirectSaleReturnID" UniqueName="DirectSaleReturnID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="DirectSaleDetailID" UniqueName="DirectSaleDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="DirectSaleReferenceID" UniqueName="DirectSaleReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridDropDownColumn DataField="ItemNatureID" UniqueName="ItemNatureID#" HeaderText="Item Nature"
                                            DataSourceID="dsItemNature" ListTextField="Description" ListValueField="ItemNatureID"
                                            DataType="System.Byte" HeaderStyle-Width="85px" HeaderStyle-Font-Bold="true">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="ItemNature" UniqueName="ItemNature" HeaderText="ItemNature"
                                            HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID#" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="[ Item Code ]"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Item" UniqueName="Item#" HeaderText="Item" HeaderStyle-Width="200px"
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Item1" UniqueName="Item1" HeaderText="Item(Org.Lang.)"
                                            HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ClassManagementID" UniqueName="ClassManagementID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="UOMID" UniqueName="UOMID#" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="UOMCode" UniqueName="UOMCode@" HeaderText="[ UOM Code ]"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Bold="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM$" HeaderText="Unit Of Measure"
                                            HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridCheckBoxColumn DataField="DecimalAllowed" HeaderText="DecimalAllowed"
                                            Visible="false" DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="75px"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridBoundColumn DataField="ReturnUnits" UniqueName="ReturnUnits#" HeaderText="Return Units"
                                            DataType="System.Decimal" HeaderStyle-Width="100px"  HeaderStyle-Font-Bold="true"
                                            ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" ></telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="PriceListID" UniqueName="PriceListID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="PriceListCode" UniqueName="PriceListCode@" HeaderText="Pricelist Code"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="PriceList" UniqueName="PriceList$$" HeaderText="Pricelist"
                                            HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="AdhocRate" UniqueName="AdhocRate" HeaderText="Adhoc Rate"
                                            DataType="System.Decimal" HeaderStyle-Width="100px" ></telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="NetSaleRate" UniqueName="NetSaleRate" HeaderText="Net Sale Rate"
                                            Visible="false" HeaderStyle-Width="150px" DataType="System.Decimal" />
                                        <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate" HeaderText="Return Rate"
                                            HeaderStyle-Font-Bold="false" DataType="System.Decimal" HeaderStyle-Width="100px"
                                            ItemStyle-HorizontalAlign="Right" ></telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="CompareRate" UniqueName="CompareRate" HeaderText="CompareRate"
                                            Visible="true" HeaderStyle-Width="100px" DataType="System.Decimal"  />
                                        <telerik:GridBoundColumn DataField="PenaltyAmount" UniqueName="PenaltyAmount" HeaderText="Penalty Amount"
                                            HeaderStyle-Width="100px" DataType="System.Decimal"  ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" FooterText="Total : "></telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                            Aggregate="Custom" FooterText=" " ItemStyle-HorizontalAlign="Right" DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" FooterStyle-HorizontalAlign="Right"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="TCDAmount" UniqueName="TCDAmount" HeaderText="TCDAmount"
                                            Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="ItemTCDAmount" Aggregate="Custom" UniqueName="ItemTCDAmount"
                                            FooterText="Total ItemTCD: " HeaderText="Item TCD Amount" Visible="false" HeaderStyle-Width="100px"
                                            DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="ItemTCDDiscountAmount" Aggregate="Custom" UniqueName="ItemTCDDiscountAmount"
                                            FooterText="Total ItemTCD Disc: " HeaderText="Item TCD Discount Amount" Visible="false"
                                            HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="SuspenseAmount" UniqueName="SuspenseAmount"
                                            HeaderText="SuspenseAmount" Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal"
                                            NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="NetAmount" UniqueName="NetAmount" HeaderText="NetAmount"
                                            Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridDropDownColumn DataField="ReplacementModeID" UniqueName="ReplacementModeID#"
                                            HeaderText="Replacement Mode" HeaderStyle-Width="150px" DataType="System.Byte"
                                            DataSourceID="dsReplacementMode" ListTextField="Description" ListValueField="ReplacementModeReturnID"
                                            Visible="false">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="ReplacementMode" UniqueName="ReplacementMode"
                                            HeaderText="Replacement Mode" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="ReasonUserDefineTypeID" UniqueName="ReasonUserDefineTypeID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="ReasonUserDefineTypeCode" UniqueName="ReasonUserDefineTypeCode@"
                                            HeaderText="Reason Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="ReasonUserDefineType" UniqueName="ReasonUserDefineType$$"
                                            HeaderText="Reason" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDropDownColumn DataField="StockTypeID" UniqueName="StockTypeID#" HeaderText="Stock Type"
                                            DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockType" ListTextField="Description"
                                            ListValueField="StockTypeID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="StockType" UniqueName="StockType" HeaderText="Stock Type"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="100px"
                                            Visible="false" />
                                        <telerik:GridDropDownColumn DataField="StockSubTypeID" UniqueName="StockSubTypeID#"
                                            HeaderText="Stock Sub Type" DataType="System.Byte" HeaderStyle-Width="100px"
                                            DataSourceID="dsStockSubType" ListTextField="Description" ListValueField="StockSubTypeID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="StockSubType" UniqueName="StockSubType" HeaderText="Stock Sub Type"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="100px"
                                            Visible="false" />
                                        <telerik:GridDropDownColumn DataField="StockStatusID" UniqueName="StockStatusID#"
                                            HeaderText="Stock Status" DataType="System.Byte" HeaderStyle-Width="100px" DataSourceID="dsStockStatus"
                                            ListTextField="Description" ListValueField="StockStatusID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="StockStatus" UniqueName="StockStatus" HeaderText="Stock Status"
                                            DataType="System.String" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="100px"
                                            Visible="false" />
                                        <telerik:GridNumericColumn DataField="GroupTCDID" UniqueName="GroupTCDID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="GroupTCDCode" UniqueName="GroupTCDCode@" HeaderText="Group TCD Code"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="GroupTCD" UniqueName="GroupTCD$$" HeaderText="Group TCD"
                                            HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="Cost" UniqueName="Cost" HeaderText="Cost" DataType="System.Decimal"
                                            HeaderStyle-Width="100px" NumericType="Number" DefaultInsertValue="0" Visible="false" />
                                        <telerik:GridNumericColumn DataField="StorageLocationID" UniqueName="StorageLocationID#"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="StorageLocationCode" UniqueName="StorageLocationCode@"
                                            HeaderText="Storage Location Code" HeaderStyle-Width="160px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="StorageLocation" UniqueName="StorageLocation$"
                                            HeaderText="Storage Location" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="StorageSectionID" UniqueName="StorageSectionID#"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="StorageSectionCode" UniqueName="StorageSectionCode@"
                                            HeaderText="Storage Section Code" HeaderStyle-Width="160px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="StorageSection" UniqueName="StorageSection$"
                                            HeaderText="Storage Section" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="StorageBinID" UniqueName="StorageBinID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="StorageBinCode" UniqueName="StorageBinCode@"
                                            HeaderText="Storage Bin Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="StorageBin" UniqueName="StorageBin$" HeaderText="Storage Bin"
                                            HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org.Lang.)"
                                            HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridNumericColumn DataField="BaseUOMUnits" UniqueName="BaseUOMUnits" HeaderText="BaseUOMUnits"
                                            Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="BaseUOMUnitsRate" UniqueName="BaseUOMUnitsRate"
                                            HeaderText="BaseUOMUnitsRate" Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal"
                                            NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="NetSaleReturnRate" UniqueName="NetSaleReturnRate"
                                            HeaderText="NetSaleReturnRate" Visible="false" HeaderStyle-Width="100px" DataType="System.Decimal"
                                            NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="NetSaleReturnRateInLocal" UniqueName="NetSaleReturnRateInLocal"
                                            HeaderText="NetSaleReturnRateInLocal" Visible="false" HeaderStyle-Width="100px"
                                            DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="NetSaleReturnRateExcludingOtherGroupTCD" UniqueName="NetSaleReturnRateExcludingOtherGroupTCD"
                                            HeaderText="NetSaleReturnRateExcludingOtherGroupTCD" Visible="false" HeaderStyle-Width="100px"
                                            DataType="System.Decimal" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                             DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                              HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="PnlDeleteAll" runat="server" Visible="false">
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
                            <td colspan="2">
                                <asp:Button ID="btnDeleteAll" runat="server" Text="Delete All" CssClass="Button"
                                    OnClick="btnDeleteAll_Click" TabIndex="26" Enabled="false" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="PnlUnDeleteAll" runat="server">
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
                            <td colspan="2">
                                <asp:Button ID="btnUnDeleteAll" runat="server" Text="Undelete all" CssClass="Button"
                                    OnClick="btnUnDeleteAll_Click" Enabled="false" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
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
                            <asp:Label ID="lblPenaltyType" runat="server" Text="Penalty type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbPenaltyType" runat="server" SkinID="Finance_Combo" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbPenaltyType_SelectedIndexChanged" TabIndex="31">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPenaltyAmount" runat="server" Text="Penalty Amount"></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadNumericTextBox TabIndex="-1" ID="txtPenaltyAmount" runat="server" Enabled="false"
                                SkinID="Finance_Text_Mid" NumberFormat-DecimalDigits="4" EnabledStyle-HorizontalAlign="Right"
                                MinValue="0">
                            </telerik:RadNumericTextBox>--%>
                            <telerik:RadTextBox TabIndex="-1" ID="txtPenaltyAmount" runat="server" Enabled="false"
                                SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPenaltySalesPerson" runat="server" Text="Sales person"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPenaltySalesPersonCode" OnTextChanged="txtPenaltySalesPersonCode_TextChanged"
                                runat="server" SkinID="Finance_Text_Mid" TabIndex="32" AutoPostBack="true" ReadOnly="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPenaltySalesPersonCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" Enabled="false" OnClick="imgbtnPenaltySalesPersonCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPenaltySalesPerson" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPenaltySalesPersonID" runat="server" />
                        </td>
                        <td colspan="3">
                            <asp:Button ID="btnGeneratePenalty" runat="server" Text="Generate Penalty" CssClass="Button"
                                OnClick="btnGeneratePenalty_Click" TabIndex="32" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <%--<div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label4" runat="server" Text="Credit Note Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel" TabIndex="-1"></asp:Label></a></h3>
        <div class="Control_Holder">--%>
    <asp:Panel ID="pnlCreditNoteDetail" runat="server" Visible="false">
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
                    <asp:Label ID="lblCreditNoteNumSystem" runat="server" Text="Num. system"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox SkinID="Finance_Combo" ID="cmbCreditNoteNumSystem" runat="server"
                        AutoPostBack="true" HighlightTemplatedItems="true" EnableLoadOnDemand="false "
                        OnSelectedIndexChanged="cmbCreditNoteNumSystem_SelectedIndexChanged" TabIndex="34">
                        <ItemTemplate>
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                            Visible="false"></asp:Label>
                                        <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </ItemTemplate>
                    </telerik:RadComboBox>
                    <asp:HiddenField ID="hdfEffectiveFrom1" runat="server" />
                    <asp:HiddenField ID="hdfEffectiveTo1" runat="server" />
                </td>
                <td colspan="2">
                    <telerik:RadTextBox ID="txtCreditNoteNumSystem" runat="server" SkinID="Finance_Text_ReadOnly"
                        TabIndex="-1">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <asp:Label ID="lblCreditNoteDate" runat="server" Text="Cr. note date"></asp:Label>
                </td>
                <td>
                    <telerik:RadDatePicker ID="dtpCreditDebitNoteDate" runat="server" SkinID="Finance_DTP"
                        TabIndex="35">
                    </telerik:RadDatePicker>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblCreditNoteNumber" runat="server" Text="Cr. note no."></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox ID="txtCreditNoteNumber" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                        AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                    </telerik:RadTextBox>
                </td>
                <td>
                    <asp:Label ID="lblCreditNoteAmount" runat="server" Text="Cr. note amount"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox ID="txtCreditnoteamount" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                        AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                    </telerik:RadTextBox>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <%--  </div>
    </div>--%>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader5" runat="server" Text="TCD Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <br />
            <asp:Panel ID="pnlTCDInformation" runat="server">
                <table class="PanelTable" border="0">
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
                        <td class="TD7">
                        </td>
                        <td class="TD8">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" valign="top">
                            <telerik:RadGrid ID="grdInvoiceTCD" TabIndex="36" runat="server" SkinID="Finance_Grid_Without_Height_Max_Width_NoAddRow"
                                AllowMultiRowEdit="true" Height="220px" OnNeedDataSource="grdInvoiceTCD_NeedDataSource"
                                OnPreRender="grdInvoiceTCD_PreRender" OnItemDataBound="grdInvoiceTCD_ItemDataBound"
                                OnItemCreated="grdInvoiceTCD_ItemCreated" ShowFooter="true" OnCustomAggregate="grdInvoiceTCD_CustomAggregate">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridNumericColumn DataField="GroupTCDID" UniqueName="GroupTCDID" HeaderText="GroupTCDID"
                                            ReadOnly="true" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDID" UniqueName="TCDID" HeaderText="TCDID"
                                            ReadOnly="true" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode@" ReadOnly="true"
                                            DataType="System.String" HeaderText="TCD Code" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="TCD" UniqueName="TCD" DataType="System.String"
                                            ReadOnly="true" HeaderText="TCD" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="TCD1" UniqueName="TCD1" DataType="System.String"
                                            ReadOnly="true" HeaderText="TCD(Org. Lang.)" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="TCDType" HeaderText="TCD Type" DataType="System.String"
                                            HeaderStyle-Font-Italic="true" ReadOnly="true" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" UniqueName="TCDType">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridCheckBoxColumn DataField="HasEffectOnNetRate" HeaderText="Affecting Net Rate"
                                            DataType="System.Boolean" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                            Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="HasEffectOnNetRate" />
                                        <telerik:GridBoundColumn DataField="Percentage" UniqueName="Percentage" HeaderText="%"
                                            DataType="System.Decimal" HeaderStyle-Width="50px"  ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" FooterText="Total: " />
                                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                            Aggregate="Custom" FooterText=" " DataType="System.Decimal" 
                                            HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom"
                                            FooterStyle-VerticalAlign="Top" FooterStyle-HorizontalAlign="Right" />
                                        <telerik:GridNumericColumn DataField="SupplierID" UniqueName="SupplierID" HeaderText="SupplierID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="SupplierCode" UniqueName="SupplierCode" DataType="System.String"
                                            HeaderText="Supplier Code" HeaderStyle-Width="150px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Supplier" UniqueName="Supplier" DataType="System.String"
                                            HeaderText="Supplier" HeaderStyle-Width="250px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID"
                                            HeaderText="GeneralLedgerAccountID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" Visible="false" UniqueName="GeneralLedgerAccountCode"
                                            DataType="System.String" HeaderText="Account Code" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="GeneralLedgerAccount" Visible="false" UniqueName="GeneralLedgerAccount"
                                            DataType="System.String" HeaderText="Account" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="CommonGroupTCDDetailID" UniqueName="CommonGroupTCDDetailID"
                                            HeaderText="CommonGroupTCDDetailID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                            HeaderText="ModuleSoftwareSubComponentID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" HeaderText="ModuleID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                            HeaderText="ModuleReferenceID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="Fixed" HeaderText="Fixed" DataType="System.Boolean"
                                            ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                            Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="Fixed" />
                                        <telerik:GridNumericColumn DataField="TCDTypeID" UniqueName="TCDTypeID" HeaderText="TCDTypeID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDBasisID" UniqueName="TCDBasisID" HeaderText="TCDBasisID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDLevelID" UniqueName="TCDLevelID" HeaderText="TCDLevelID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="SerialNo"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" Visible="false" DataType="System.String"
                                            HeaderText="Remark" HeaderStyle-Width="250px" />
                                        <telerik:GridNumericColumn DataField="TCDAppliedOnID" UniqueName="TCDAppliedOnID"
                                            HeaderText="TCDAppliedOnID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="TCDAccountRuleID" UniqueName="TCDAccountRuleID"
                                            HeaderText="TCDAccountRuleID" HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="Value" UniqueName="Value" HeaderText="Value"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridNumericColumn DataField="RoundTypeID" UniqueName="RoundTypeID" HeaderText="RoundTypeID"
                                            HeaderStyle-Width="100px" Visible="false" />
                                        <telerik:GridCheckBoxColumn DataField="SupplierIsMandatory" HeaderText="SupplierIsMandatory"
                                            DataType="System.Boolean" ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                            Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="SupplierIsMandatory" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                        <td colspan="4" valign="top">
                            <asp:Panel ID="pnlTCDAmount" runat="server">
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblRoundingOffTo" runat="server" Text="Rounding off to"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox ID="cmbRoundingOffTo" runat="server" SkinID="Finance_Combo"
                                                TabIndex="37" AutoPostBack="true" OnSelectedIndexChanged="cmbRoundingOffTo_SelectedIndexChanged">
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblGrossAmount" runat="server" Text="Gross Amount"></asp:Label>
                                        </td>
                                        <%--<td>
                                            <telerik:RadNumericTextBox ID="txtGrossAmount" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>
                                        </td>--%>
                                        <td>
                                            <telerik:RadTextBox ID="txtGrossAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTCDAmount" runat="server" Text="TCD Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <%--<telerik:RadNumericTextBox ID="txtTCDAmount" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                            <telerik:RadTextBox ID="txtTCDAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDiscountAmount" runat="server" Text="Discount Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <%--<telerik:RadNumericTextBox ID="txtDiscountAmount" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                            <telerik:RadTextBox ID="txtDiscountAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblSuspenseAmount" runat="server" Text="Suspense Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <%--<telerik:RadNumericTextBox ID="txtSuspenseAmount" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                            <telerik:RadTextBox ID="txtSuspenseAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblAdjustmentAmount" runat="server" Text="Adjustment Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <%--<telerik:RadNumericTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server"
                                                SkinID="Finance_Text_Mid_AllowNegativeValues" NumberFormat-DecimalDigits="4"
                                                EnabledStyle-HorizontalAlign="Right" MaxValue="1" ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                            <telerik:RadTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server" SkinID="Finance_Text_Mid_AllowNegativeValues"
                                                EnabledStyle-HorizontalAlign="Right" ReadOnly="true" Width="80%">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNetAmount" runat="server" Text="Net Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <%--<telerik:RadNumericTextBox ID="txtNetAmount" runat="server" SkinID="Finance_Text_Mid"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" NumberFormat-DecimalDigits="4"
                                                ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                            <telerik:RadTextBox ID="txtNetAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr runat="server" visible="false">
                                        <td>
                                            <asp:Label ID="lblNetAmountIncludingOH" Visible="false" runat="server" Text="Net Amount (including OH)"></asp:Label>
                                        </td>
                                        <td>
                                            <%--<telerik:RadNumericTextBox ID="txtNetAmountIncludingOH" Visible="false" runat="server"
                                                SkinID="Finance_Text_Mid" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                NumberFormat-DecimalDigits="4" ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                            <telerik:RadTextBox ID="txtNetAmountIncludingOH" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" Visible="false" ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnCalculateTCD" runat="server" Text="Calculate TCD" CssClass="Button"
                                                ValidationGroup="GetValidation" CommandName="btnCalculateTCD" TabIndex="38" OnClick="btnCalculateTCD_Click" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTotalItemTCDAmount" runat="server" Visible="false" Text="Total Item TCD Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <%--<telerik:RadNumericTextBox ID="txtTotalItemTCDAmount" Visible="false" runat="server"
                                                SkinID="Finance_Text_Mid" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                NumberFormat-DecimalDigits="4" ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                            <telerik:RadTextBox ID="txtTotalItemTCDAmount" Visible="false" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTotalItemDiscountAmount" runat="server" Visible="false" Text="Total Item Discount Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <%--<telerik:RadNumericTextBox ID="txtTotalItemDiscountAmount" Visible="false" runat="server"
                                                SkinID="Finance_Text_Mid" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                NumberFormat-DecimalDigits="4" ReadOnly="true">
                                            </telerik:RadNumericTextBox>--%>
                                            <telerik:RadTextBox ID="txtTotalItemDiscountAmount" Visible="false" runat="server"
                                                SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4" TabIndex="-1" EnabledStyle-HorizontalAlign="Right"
                                                ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <asp:Panel ID="pnlAdditionalInformation" runat="server" Visible="false">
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
                    <asp:Label ID="lblOtherGroupTCD" runat="server" Text="Other Group TCD"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOtherGroupTCDCode" runat="server"
                        TabIndex="39" SkinID="Finance_Text_Mid" AutoPostBack="true" OnTextChanged="txtOtherGroupTCDCode_TextChanged">
                    </telerik:RadTextBox>
                    <asp:ImageButton TabIndex="-1" ID="imgbtnOtherGroupTCD" runat="server" ImageUrl="../Image/Component_Search.png"
                        OnClick="imgbtnOtherGroupTCD_click" />
                </td>
                <td colspan="2">
                    <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOtherGroupTCDDescription"
                        runat="server" SkinID="Finance_Text_ReadOnly" TabIndex="-1">
                    </telerik:RadTextBox>
                    <asp:HiddenField ID="hdfOtherGroupTCDID" runat="server" />
                    <asp:HiddenField ID="hdfOtherGroupTCDAmount" runat="server" />
                </td>
                <td valign="middle" align="center">
                    <asp:LinkButton ID="lnkbtnOtherTCD" Enabled="false" TabIndex="40" runat="server"
                        Text="Set Other Group TCD" CssClass="Operation_Button"></asp:LinkButton>
                </td>
            </tr>
        </table>
    </asp:Panel>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblVoucherInformation" runat="server" Text="Voucher Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlVoucherInformation" runat="server">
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
                            <asp:Label ID="lblAmount" runat="server" Text="Amount"></asp:Label>
                        </td>
                        <td>
                            <%--<telerik:RadNumericTextBox ID="txtAmount" runat="server" SkinID="Finance_Text_Mid"
                                MinValue="0" EnabledStyle-HorizontalAlign="Right" TabIndex="41" AutoPostBack="true"
                                MaxValue="922337203685477.5807" NumberFormat-DecimalDigits="2" NumberFormat-DecimalSeparator="."
                                ReadOnly="true">
                            </telerik:RadNumericTextBox>--%>
                            <telerik:RadTextBox ID="txtAmount" runat="server" SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4"
                                TabIndex="41" AutoPostBack="true" EnabledStyle-HorizontalAlign="Right" ReadOnly="true">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPayee" runat="server" Text="Payee" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPayee" runat="server" SkinID="Finance_Text_Mid" TabIndex="42">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblBankDate" runat="server" Text="Bank date"></asp:Label>
                        </td>
                        <%--<td>
                            <asp:TextBox ID="txtBankDate" runat="server" SkinID="Finance_TextBox_For_Date" ReadOnly="true"
                                TabIndex="-1" />
                        </td>--%>
                        <td>
                                <telerik:RadDatePicker ID="txtBankDate" Enabled="false" runat="server" SkinID="Finance_DTP" TabIndex="-1">
                                </telerik:RadDatePicker>
                            </td>
                        <td colspan="3">
                            <asp:Button ID="btnGetPaymentAmount" runat="server" Text="Get payment amt." CssClass="Button"
                                TabIndex="43" OnClick="btnGetPaymentAmount_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPaymentRoute" runat="server" Text="Payment route" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbPaymentRoute" runat="server" SkinID="Finance_Combo" AutoPostBack="True"
                                TabIndex="44" OnSelectedIndexChanged="cmbPaymentRoute_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPaymentMode" runat="server" Text="Payment mode" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbPaymentMode" runat="server" SkinID="Finance_Combo" TabIndex="45"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbPaymentMode_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblBankCash" runat="server" Text="Bank / Cash " SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBankCashCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="True" TabIndex="46" OnTextChanged="txtBankCashCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnBankCashCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnBankCashCode_click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtBankCashDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfBankID" runat="server" />
                            <asp:HiddenField ID="hdfCashID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblInstrumentNumber" runat="server" Text="Instrument number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtInstrumentNumber" runat="server" SkinID="Finance_Text_Mid"
                                TabIndex="47" AutoCompleteType="Disabled" ReadOnly="true">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblInstrumentDate" runat="server" Text="Instrument date"></asp:Label>
                        </td>
                       <%-- <td class="calendar">
                            <asp:TextBox ID="txtInstrumentDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" ReadOnly="true"
                                TabIndex="48" />
                            <asp:Calendar ID="calInstrumentDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calInstrumentDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceInstrumentDate" runat="server" TargetControlID="txtInstrumentDate"
                                PopupControlID="calInstrumentDate" BehaviorID="InstrumentDate">
                            </asp:PopupControlExtender>
                        </td>--%>
                            <td>
                            <telerik:RadDatePicker ID="dtpInstrumentDate" runat="server" SkinID="Finance_DTP" TabIndex="48">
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
                <asp:Label ID="lblReversalInformation" runat="server" Text="Reversal Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlReversalInfo" runat="server">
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
                            <asp:Label ID="lblReversalNumber" runat="server" Text="Reversal number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReversalNumber" runat="server" SkinID="Finance_Text_Mid"
                                TabIndex="49">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnReversalNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnReversalNumber_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfRevarsalDirectSaleReturnID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblReversalDate" runat="server" Text="Reversal date"></asp:Label>
                        </td>
                        <%--<td class="calendar">
                            <asp:TextBox ID="txtReversalDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="50" />
                            <asp:Calendar ID="calReversalDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calReversalDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceReversalDate" runat="server" TargetControlID="txtReversalDate"
                                PopupControlID="calReversalDate" BehaviorID="ReversalDate" />
                        </td>--%>
                                <td>
                                <telerik:RadDatePicker ID="dtpReversalDate" runat="server" SkinID="Finance_DTP" TabIndex="50">
                                </telerik:RadDatePicker>
                                </td>
                        <td>
                            <asp:Label ID="lblReversalRemark" runat="server" Text="Reversal remark"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtReversalRemark" runat="server" SkinID="Finance_Text_Remark_SingleLine"
                                Width="95%" TabIndex="51">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
<%--    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader4" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlAdditionalInformation1" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td style="width: 20%">
                            <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                TabIndex="53" CssClass="Operation_Button"></asp:LinkButton>
                        </td>
                        <td style="width: 20%">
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
    </div>--%>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="61"></asp:LinkButton>
                    <%--<telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        AutoPostBack="true" DataType="System.Int32" OnTextChanged="txtRecord_TextChanged"
                        TabIndex="62">
                    </telerik:RadNumericTextBox>--%>
                    <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        TabIndex="62" OnTextChanged="txtRecord_TextChanged" AutoPostBack="true">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"
                        TabIndex="63"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="64"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="65"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <telerik:RadComboBox SkinID="Finance_Combo_Without_Width" EnableEmbeddedSkins="false"
                        ID="cmbInvoice" TabIndex="54" runat="server" OnSelectedIndexChanged="cmbInvoice_SelectedIndexChanged"
                        AutoPostBack="true">
                    </telerik:RadComboBox>
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" SkinID="Finance_Operation_Button" OnClick="btnPrint_Click" CommandName="Print"
                        TabIndex="54" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        SkinID="Finance_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                        CommandName="Save" TabIndex="55" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" SkinID="Finance_Operation_Button" CommandName="Search" OnClick="btnSearch_Click"
                        TabIndex="56" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" SkinID="Finance_Operation_Button" OnClick="btnClear_Click" CommandName="Clear"
                        TabIndex="57" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="Finance_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                        TabIndex="58" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" SkinID="Finance_Operation_Button" CommandName="SaveAndAuthorize"
                        ValidationGroup="SavingValidation" OnClick="btnSaveAndAuthorize_Click" TabIndex="59" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="60" OnClick="btnLanguage_Click" />
                    <%--<asp:Button ID="btnChange" runat="server" SkinID="Finance_Operation_Button" OnClick="btnChange_Click"
                        Visible="false" />--%>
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
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="MetaCube_vSummary" />
                        <asp:ValidationSummary ID="vGetDetail" runat="server" ValidationGroup="GetDetailValidation"
                            SkinID="MetaCube_vSummary" />
                        <telerik:RadWindow ID="RadWindow1" runat="server" ShowContentDuringLoad="true" Behaviors="Close, Move, Resize"
                            Title="Validation Errors" Height="300px" Width="300px" Font-Names="Lucida Fax"
                            Font-Size="Small" />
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
        </table>
    </telerik:RadToolTip>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvCompanyCode" runat="server" ControlToValidate="txtCompanyCode"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvNumberingSystem" runat="server" ControlToValidate="cmbNumberingSystem"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvOrganizationUnitCode" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="false"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvWarehouseCode" runat="server" ControlToValidate="txtWarehouseCode"
            Display="None" ErrorMessage="" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="false"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSalesOrganizationCode" runat="server" ControlToValidate="txtSalesOrganizationCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvDistributionChannel" runat="server" ControlToValidate="txtDistributionChannelCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvInvoiceNumber" runat="server" ControlToValidate="txtInvoiceNumber"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" Enabled="false"
            SetFocusOnError="True"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvInvoiceDate" runat="server" ControlToValidate="dtpInvoiceDate"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="True"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSaleType" runat="server" ControlToValidate="txtSaleTypeCode"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="True"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSalesSalesPerson" runat="server" ControlToValidate="txtSalesSalesPersonCode"
            Enabled="false" Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"
            SetFocusOnError="True"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvSalesReturnSalesPerson" runat="server" ControlToValidate="txtSalesReturnSalesPersonCode"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="True"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomerType" runat="server" ControlToValidate="cmbCustomerType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqvfCustomerCode" runat="server" ControlToValidate="txtCustomerCode"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" Enabled="false"
            SetFocusOnError="True"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCustomerName" runat="server" Enabled="false"
            ControlToValidate="txtCustomerName" Display="None" ErrorMessage="*" SetFocusOnError="True"
            ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvExchangeRate" runat="server" ControlToValidate="txtExchangeRate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCreditDebitNoteDate" runat="server" ControlToValidate="dtpCreditDebitNoteDate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="false"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCreditDebitNumSystemID" runat="server" ControlToValidate="cmbCreditNoteNumSystem"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Enabled="false"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReversalDate" runat="server" ControlToValidate="dtpReversalDate"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"
            Enabled="false"> </asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvPayee" runat="server" ControlToValidate="txtPayee"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="True"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvPaymentRoute" runat="server" ControlToValidate="cmbPaymentRoute"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvPaymentMode" runat="server" ControlToValidate="cmbPaymentMode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvBankCashCode" runat="server" ControlToValidate="txtBankCashCode"
            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="True"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvInstrumentNumber" runat="server" ControlToValidate="txtInstrumentNumber"
            Display="None" Enabled="false" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvInstrumentDate" runat="server" ControlToValidate="dtpInstrumentDate"
            Display="None" Enabled="false" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvDirectSaleNo" runat="server" ControlToValidate="txtDirectSaleNumber"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="GetDetailValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    <asp:SqlDataSource ID="dsItemNature" runat="server" OnInit="dsItemNature_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockType" runat="server" OnInit="dsStockType_Init"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockSubType" runat="server" OnInit="dsStockSubType_Init">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="dsStockStatus" runat="server" OnInit="dsStockStatus_Init">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="dsReplacementMode" runat="server" OnInit="dsReplacementMode_Init">
    </asp:SqlDataSource>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:HiddenField ID="hdfFixedColumnText2" runat="server" Value="1" />
    </form>
</body>
</html>
