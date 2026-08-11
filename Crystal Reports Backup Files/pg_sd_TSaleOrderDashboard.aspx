<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_TSaleOrderDashboard.aspx.cs"
    Inherits="DentaSoft.SalesDistribution.pg_sd_TSaleOrderDashboard" Theme="SalesDistributionSkin"
    StylesheetTheme="MetaCubeSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }



            function Open_SaleOrder_Page(varImpression) {
                debugger;
                var oWnd = radopen("../SalesDistribution/pg_sd_TSaleOrder.aspx?TransactionNumber=" + varImpression, "RadWindow1");
                oWnd.Center();
            }





        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMJobEntryRegister" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpItemDeliveryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice1" UpdatePanelRenderMode="Inline" />
                         
                        <%-- <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSaleOrderDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbStatusset" UpdatePanelRenderMode="Inline" />--%>
                        <%--<telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />--%>
                        <%--<telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />--%>

                         
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="CustReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="ItemReport" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="BackOrderReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                 <telerik:AjaxSetting AjaxControlID="btnSave">
                   <UpdatedControls>
                     <telerik:AjaxUpdatedControl ControlID="pnlgDashboardSaleOrderReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlgDashboardSaleOrderCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardCustomer" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="grdBackOrderDashboard" UpdatePanelRenderMode="Inline" />
                        <%--  
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpItemDeliveryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationunitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkShowLessClosingStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="optCustomRange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />--%>
                     <%--   <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderRefID" UpdatePanelRenderMode="Inline" />--%>
                      <%--  <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSaleOrderDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfStatusID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSetIsFromMvc" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatusset" UpdatePanelRenderMode="Inline" />--%>

                        <%-- <telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                       <%-- <telerik:AjaxUpdatedControl ControlID="imgbtnSaleOrderNo" UpdatePanelRenderMode="Inline" />--%>
                        <%-- <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSaleOrderDate" UpdatePanelRenderMode="Inline" />
                    
                         <telerik:AjaxUpdatedControl ControlID="cmbStatusset" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderRefID" UpdatePanelRenderMode="Inline" />--%>


                        <%--   <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlgDashboardSaleOrderReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlgDashboardSaleOrderCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardCustomer" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="grdBackOrderDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpItemDeliveryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationunitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkShowLessClosingStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="optCustomRange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderRefID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSaleOrderDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfStatusID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSetIsFromMvc" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatusset" UpdatePanelRenderMode="Inline" />

                        <%-- <telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                       <%-- <telerik:AjaxUpdatedControl ControlID="imgbtnSaleOrderNo" UpdatePanelRenderMode="Inline" />--%>
                        <%-- <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSaleOrderDate" UpdatePanelRenderMode="Inline" />
                    
                         <telerik:AjaxUpdatedControl ControlID="cmbStatusset" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderRefID" UpdatePanelRenderMode="Inline" />--%>


                        <%--   <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationunitcode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationunitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationunit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="lblInvoiceChargeNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNoteNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />

               

                         <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />

                          <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />

                          <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationunit">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl ControlID="lblInvoiceChargeNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationunit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationunitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationunit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNoteNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDeliveryBoyEMP">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optCustomRange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optCustomRange">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--   Tooltip Order Detalis start--%>
                <telerik:AjaxSetting AjaxControlID="lnkbtnOrderDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardOrderDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSaleOrderDashboardOrderDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlgDashboardSaleOrderCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

               

                <%--   Tooltip Order Detalis start--%>
                <%--   Tooltip Delivery Detalis Customer start--%>
                <telerik:AjaxSetting AjaxControlID="lnkbtnDeliveryDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDeliveryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSaleOrderDeliveryDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlgDashboardSaleOrderCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--   Tooltip Delivery Detalis Customer start--%>


                 <telerik:AjaxSetting AjaxControlID="lnkbtnDeliveryDetailsBackOrder"> 
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBackOrderDeliveryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdBackOrderDashboard" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdBackOrderDeliveryDetail">
                    <UpdatedControls>
                       <%-- <telerik:AjaxUpdatedControl ControlID="pnlBackOrderDashboard" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                

                <%--   Tooltip Delivery Detalis Item start--%>
                <telerik:AjaxSetting AjaxControlID="lnkbtnItemDeliveryDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderItemDeliveryDetail" UpdatePanelRenderMode="inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpItemDeliveryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardItem" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSaleOrderItemDeliveryDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardItem" UpdatePanelRenderMode="inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpItemDeliveryDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--   Tooltip Delivery Detalis Item End--%>
                <telerik:AjaxSetting AjaxControlID="grdSaleOrderItemDeliveryDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardItem" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSaleOrderDashboardOrderDetail">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                  <telerik:AjaxSetting AjaxControlID="tltpOrderDetalis">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="CustReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="ItemReport" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="BackOrderReport" UpdatePanelRenderMode="Inline" />
                        <%--  <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardCustomer" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardItem" UpdatePanelRenderMode="Inline" />--%>

                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpBackOrderDeliveryDetails" UpdatePanelRenderMode="Inline" />

                       <%-- <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSaleOrderNo" UpdatePanelRenderMode="Inline" />--%>

                        

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSaleOrderDashboardCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                 <telerik:AjaxSetting AjaxControlID="lnkbtnBackOrderDeliveryDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBackOrderDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>

                 <telerik:AjaxSetting AjaxControlID="grdBackOrderDashboard">
                    <UpdatedControls>
                         <telerik:AjaxUpdatedControl ControlID="grdBackOrderDashboard" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                 
              

               <%-- <telerik:AjaxSetting AjaxControlID="lnkbtnOrderDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardOrderDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardCustomer" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSaleOrderDashboardOrderDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlgDashboardSaleOrderCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>




                 <%--  <telerik:AjaxSetting AjaxControlID="grdBackOrderDeliveryDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlBackOrderDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpBackOrderDeliveryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>

                 
                <telerik:AjaxSetting AjaxControlID="grdSaleOrderDashboardItem">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpItemDeliveryDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCustomerProductDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerProductDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlgDashboardSaleOrderCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpOrderDetalis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDeliveryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReportType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="CustReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="ItemReport" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="BackOrderReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnItem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkShowLessClosingStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitcode" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="hdfOrganizationunitID" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="hdfLoginOULegacyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="optDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="optCustomRange" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="chkShowLessClosingStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationunit" UpdatePanelRenderMode="Inline" />

                         <telerik:AjaxUpdatedControl ControlID="ItemReport" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="BackOrderReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="CustReport" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardItem" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="grdBackOrderDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSaleOrderDashboardCustomer" UpdatePanelRenderMode="Inline" />

                         <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderNo" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderRefID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="dtpSaleOrderDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfStatusID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbStatusset" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="lblSetIsFromMvc" UpdatePanelRenderMode="Inline" />
            


                    </UpdatedControls>
                </telerik:AjaxSetting>



               <%-- <telerik:AjaxSetting AjaxControlID="cmbStatusset">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbStatusset" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtSaleOrderNo">
                    <UpdatedControls>
                         <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                       <%-- <telerik:AjaxUpdatedControl ControlID="imgbtnSaleOrderNo" UpdatePanelRenderMode="Inline" />--%>
                        <%-- <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderRefID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpSaleOrderDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfStatusID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatusset" UpdatePanelRenderMode="Inline" />--%>
                         <%--<telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="CustReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="ItemReport" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="BackOrderReport" UpdatePanelRenderMode="Inline" />
                        <%-- <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="dtpSaleOrderDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSetIsFromMvc" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStausFalse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatusset" UpdatePanelRenderMode="Inline" />

                         <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />

                         <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderRefID" UpdatePanelRenderMode="Inline" />
                      <telerik:AjaxUpdatedControl ControlID="hdfSaleOrderNo" UpdatePanelRenderMode="Inline" />
                        
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlStatus" UpdatePanelRenderMode="Inline" />--%>
                        <%--<telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSaleOrderNo">
                    <UpdatedControls>
                        <%--<telerik:AjaxUpdatedControl ControlID="imgbtnSaleOrderNo" UpdatePanelRenderMode="Inline" />--%>
                      
                        <telerik:AjaxUpdatedControl ControlID="CustReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="ItemReport" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="BackOrderReport" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="dtpSaleOrderDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSetIsFromMvc" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStausFalse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatusset" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="lblStatusset" UpdatePanelRenderMode="Inline" />--%>
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlStatus" UpdatePanelRenderMode="Inline" />--%>
                       <%-- <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />--%>

                        
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>



            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SALE ORDER DASHBOARD" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlgDashboardSaleOrderReport" runat="server">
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
                            <td>
                                <asp:Label ID="lblReportType" runat="server" Text="Report Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbReportType" runat="server" SkinID="SalesDistribution_Combo_Max" TabIndex="1" OnSelectedIndexChanged="cmbReportType_SelectedIndexChanged" AutoPostBack="true">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="Customer" Value="1" Selected="True"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Item" Value="2"></telerik:RadComboBoxItem>
                                         <telerik:RadComboBoxItem Text="Back Order" Value="3"></telerik:RadComboBoxItem>
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="SalesDistribution_Combo"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged" TabIndex="2" Visible="true">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOrganizationunitcode" runat="server" Text="Org. unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOrganizationunitcode" runat="server"
                                    SkinID="SalesDistribution_Text_Mid" AutoPostBack="true" ReadOnly="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationunit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    Enabled="false" TabIndex="-1" OnClick="imgbtnOrganizationUnit_Click" />

                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOrganizationUnit"
                                    runat="server" SkinID="SalesDistribution_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfOrganizationunitID" runat="server" />
                                <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                                <asp:HiddenField ID="hdfLoginOULegacyCode" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerCode" runat="server"
                                    SkinID="SalesDistribution_Text_Mid" AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged"
                                    TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerCode_click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerDescription" runat="server"
                                    SkinID="SalesDistribution_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDeliveryBoyEMP" runat="server" Text="Sales Person"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="SalesDistribution_Text_Mid" ID="txtEmployeeCode" runat="server"
                                    OnTextChanged="txtEmployeeCode_TextChanged" AutoPostBack="true" TabIndex="3"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDeliveryBoyEMP" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnEmployee_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfEmplyeeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtItemCode" runat="server" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemCode_TextChanged" SkinID="SalesDistribution_Text_Mid" TabIndex="4">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnItem" runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgbtnItem_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfItemID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtItem" runat="server" SkinID="SalesDistribution_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>


                        </tr>

                        <tr>
                            <td>
                                <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    CausesValidation="true" Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged"
                                    TextAlign="Right" TabIndex="5" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="SalesDistribution_Combo_Mid" ID="cmbDuration" runat="server"
                                    OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true"
                                    TabIndex="6">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    CausesValidation="true" Text="Custom range from" OnCheckedChanged="optCustomRange_CheckedChanged"
                                    TextAlign="Right" TabIndex="7" />
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="SalesDistribution_DTP"
                                    TabIndex="8">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="SalesDistribution_DTP" TabIndex="9">
                                </telerik:RadDatePicker>
                            </td>
                            <td colspan="2">

                                <asp:CheckBox ID="chkShowLessClosingStock" runat="server" Text="Show only Less Closing Stock Item" TabIndex="10" />
                                &nbsp;
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="11" />
                            </td>
                        </tr>

                        <tr>



                            <td colspan="6"></td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%-- status start--%>
        <div class="Control_Holder_Head" runat="server">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label6" runat="server" Text="Status Change" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="PnlStatus" runat="server">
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
                            <td class="TD1_9"></td>
                            <td class="TD1_10"></td>
                            <td class="TD1_11"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSaleOrderNo" runat="server" Text="Sale Order no."  ></asp:Label>
                                <asp:HiddenField ID="hdfSaleOrderNo" runat="server" />
                                <asp:HiddenField ID="hdfSaleOrderRefID" runat="server" />
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSaleOrderNo" runat="server" SkinID="SalesDistribution_Text_Mid"
                                    AutoCompleteType="Disabled" TabIndex="12" MaxLength="16" AutoPostBack="true" OnTextChanged="txtSaleOrderNo_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSaleOrderNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSaleOrderNo_Click" TabIndex="-1" />
                            </td>
                            <td>
                                <asp:Label ID="lblOrderDate" runat="server" Text="Sale Order date" SkinID="RequiredField"></asp:Label>
                            </td>

                            <td>
                                <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpSaleOrderDate" runat="server"
                                    TabIndex="13" Enabled="false">
                                </telerik:RadDatePicker>
                            </td>
                            <td>

                                <asp:Label ID="Label8" runat="server" Text="Last Status :"></asp:Label>
                                <asp:HiddenField ID="hdfStatusID" runat="server" />
                           
                                <asp:Label ID="lblStatusset" runat="server" SkinID="RequiredField"></asp:Label>
                                 <asp:HiddenField ID="hdfIsDirectSale" runat="server" />                                  
                                <telerik:RadComboBox ID="cmbStausFalse" runat="server" SkinID="SalesDistribution_Combo"
                                    AutoPostBack="true" TabIndex="2" Visible="false">
                                </telerik:RadComboBox>


                            </td>
                           
                            <td>
                                 <asp:Label ID="lblISFromMVC" runat="server" Text="Is From MVC :"></asp:Label>
                                <asp:HiddenField ID="hdfIsFromMVC" runat="server" />
                                <asp:Label ID="lblSetIsFromMvc" runat="server" SkinID="RequiredField"></asp:Label>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label9" runat="server" Text="Next Status:" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatusset" runat="server" SkinID="SalesDistribution_Combo"
                                    AutoPostBack="true" TabIndex="14" Visible="true">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn_TurGreen" OnClick="btnSave_Click"
                                    TabIndex="15" />

                            </td>
                            <td>
                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn_TurGreen"
                                    OnClick="btnClear_Click" CommandName="Clear" TabIndex="16" />

                            </td>

                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%-- status End--%>

        <%-- Report by Customer start--%>
        <div class="Control_Holder_Head" id="CustReport" runat="server">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Customer Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlgDashboardSaleOrderCustomer" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdSaleOrderDashboardCustomer" runat="server" Simple="Simple" AutoGenerateColumns="false"
                                    AlternatingItemStyle-BackColor="WhiteSmoke" GridLines="Both" SkinID="SalesDistribution_Grid_Without_Height"
                                    OnPreRender="grdSaleOrderDashboardCustomer_PreRender" AllowMultiRowEdit="true" Height="500px"
                                    OnNeedDataSource="grdSaleOrderDashboardCustomer_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdSaleOrderDashboardCustomer_PageIndexChanged" TabIndex="22" ItemStyle-BorderStyle="Solid"
                                    HeaderStyle-BorderStyle="Solid"
                                    OnItemCreated="grdSaleOrderDashboardCustomer_ItemCreated"
                                    ShowFooter="true" OnItemDataBound="grdSaleOrderDashboardCustomer_ItemDataBound"
                                    ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" IgnorePaging="true" FileName="CouponDashboard">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" Width="100%" GridLines="Both">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="btnExport_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridNumericColumn DataField="SaleOrderID" UniqueName="SaleOrderID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                              <telerik:GridNumericColumn DataField="SaleOrderReferenceID" UniqueName="SaleOrderReferenceID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="OU"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="OUID" UniqueName="OUID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />

                                            <%-- <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Transaction Number"
                                                HeaderStyle-Width="125px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                            </telerik:GridBoundColumn>--%>
                                            <telerik:GridTemplateColumn UniqueName="TransactionNumber" DataField="TransactionNumber" HeaderStyle-Width="100px" HeaderText="Transaction Number"
                                                HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTransactionNumber" runat="server" Text='<%# Eval("TransactionNumber")%>'
                                                        OnClick="lnkbtnTransactionNumber_Click" ForeColor="Blue"></asp:LinkButton>
                                                    <asp:HiddenField ID="TransactionNumber" runat="server" Value='<%# Eval("TransactionNumber")%>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                             <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="TransactionNumber"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn UniqueName="OrderDetails" HeaderText="Order Details" HeaderStyle-Width="100px"
                                                SortExpression="OrderDetails" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnOrderDetails" runat="server" Text="OrderDetails"
                                                        OnClick="lnkbtnOrderDetails_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate" HeaderText="Transaction Date"
                                                DataFormatString="{0:dd-MM-yyyy}"
                                                DataType="System.DateTime" HeaderStyle-Width="100px" Visible="true" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status"
                                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="NetAmount" UniqueName="NetAmount" HeaderText="NetAmount"
                                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                DataType="System.String" HeaderStyle-Width="100px" Visible="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                DataType="System.String" HeaderStyle-Width="100px" Visible="true" ReadOnly="true" />
                                            <telerik:GridDateTimeColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                DataType="System.DateTime" HeaderStyle-Width="140px" Visible="true" ReadOnly="true" />

                                            <telerik:GridTemplateColumn UniqueName="DeliveryDetails" HeaderText="DeliveryDetails" HeaderStyle-Width="100px"  
                                                SortExpression="DeliveryDetails" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnDeliveryDetails" runat="server" Text='<%# Eval("DeliveryDetails") %>'
                                                        OnClick="lnkbtnDeliveryDetails_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                             <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />

                                             <telerik:GridNumericColumn DataField="BalanceUnit" UniqueName="BalanceUnit" Visible="false"
                                                NumericType="Number" DataType="System.Int32"   DataFormatString="{0:N0}" />
                                             <telerik:GridNumericColumn DataField="ClosingStock" UniqueName="ClosingStock" Visible="false"
                                                NumericType="Number" DataType="System.Int32"  DataFormatString="{0:N0}" />
                                             <telerik:GridNumericColumn DataField="IsLessClosingStock" UniqueName="IsLessClosingStock" Visible="false"
                                                NumericType="Number" DataType="System.Int32"  DataFormatString="{0:N0}" />
                                            <telerik:GridBoundColumn DataField="IsFromMVC" UniqueName="IsFromMVC" HeaderText="Is From MVC"
                                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.Boolean" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="false">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
 
            </div>
            <table class="OperationButton_Table" border="0" style="display: none">
                <tr>
                    <td valign="middle" align="right">
                        <asp:Panel ID="pnlOperationButton1" runat="server">
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                                Width="45px" CommandName="Delete" TabIndex="9" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </div>
        <%-- Report by Customer End--%>


        <div id="tltp">
            <%-- tool tip order details start--%>

            <telerik:RadToolTip ID="tltpOrderDetalis" Position="TopCenter" Animation="Resize" runat="server"
                IsClientID="true" ManualClose="true" Skin="Web20" Width="1200px" Height="450px"
                ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                <asp:Label ID="Label2" runat="server" Text="Order Detail Information" Style="font-weight: bold; color: blue;margin-left: 475px;"></asp:Label>
                 <div style="border: 2px solid #a1a1a1; padding: 10px 40px; background-color: cornsilk; font-weight: bold; border-radius: 25px; margin-left: 40px; margin-right: 40px;width: 972px;margin-top:5px;">
                    <table>
                        <tr align="center">

                            <asp:Label ID="tltpOrderDetailsCustomer" runat="server" Text="OrderDetailsCustomer" style="font-family: revert; font-size: 15px;font-weight: 500;color: blue;"></asp:Label>
                         
                        </tr>
                    </table>
                </div> 
                <telerik:RadGrid ID="grdSaleOrderDashboardOrderDetail" runat="server" AutoGenerateColumns="false" SkinID="SalesDistribution_Grid_Without_Height"
                    TabIndex="-1" AllowMultiRowEdit="true" OnItemCreated="grdSaleOrderDashboardOrderDetail_ItemCreated" GridLines="Both"  OnItemCommand="grdSaleOrderDashboardOrderDetail_ItemCommand"
                    OnPreRender="grdSaleOrderDashboardOrderDetail_PreRender">

                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="OrderDetail">
                        <Excel FileExtension="xls" />
                        <Pdf PageTitle="Report" Title="Report" />
                    </ExportSettings>
                    <MasterTableView CommandItemDisplay="Top">
                        <CommandItemTemplate>
                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                runat="server" />
                        </CommandItemTemplate>
                        <Columns>
                            <telerik:GridNumericColumn DataField="OUID" UniqueName="OUID" Visible="false"
                                NumericType="Number" DataType="System.Int32" />
                            <telerik:GridNumericColumn DataField="SaleOrderID" UniqueName="SaleOrderID" Visible="false"
                                NumericType="Number" DataType="System.Int32" />
                             <telerik:GridNumericColumn DataField="SaleOrderReferenceID" UniqueName="SaleOrderReferenceID" Visible="false"
                                NumericType="Number" DataType="System.Int32" />
                            <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                NumericType="Number" DataType="System.Int32" />
                            <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="OU"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Transaction Number"
                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                            </telerik:GridBoundColumn>

                             
                            <telerik:GridTemplateColumn UniqueName="TransactionNumber" DataField="TransactionNumber" HeaderStyle-Width="100px" HeaderText="Transaction Number"
                                                HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTransactionNumber" runat="server" Text='<%# Eval("TransactionNumber")%>'
                                                        OnClick="lnkbtnTransactionNumber_Click" ForeColor="Blue"></asp:LinkButton>
                                                    <asp:HiddenField ID="TransactionNumber" runat="server" Value='<%# Eval("TransactionNumber")%>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                            <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate" HeaderText="Transaction Date" DataFormatString="{0:dd-MM-yyyy}"
                                DataType="System.DateTime" HeaderStyle-Width="80px" Visible="true" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status"
                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                            </telerik:GridBoundColumn>
                             <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                NumericType="Number" DataType="System.Int32" />
                            <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM" HeaderText="UOM"
                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="true">
                            </telerik:GridBoundColumn>
                            <telerik:GridNumericColumn DataField="OrderUnit" UniqueName="OrderUnit" HeaderText="Order Unit" Visible="true"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}"  />
                            <telerik:GridNumericColumn DataField="DeliveredUnit" UniqueName="DeliveredUnit" HeaderText="Delivered Unit" Visible="true"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}"  />
                            <telerik:GridNumericColumn DataField="BalanceUnit" UniqueName="BalanceUnit" HeaderText="Balance Unit" Visible="true"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}"  />
                            <telerik:GridNumericColumn DataField="ClosingStock" UniqueName="ClosingStock" HeaderText="Closing Stock" Visible="true"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N0}" />
                            <telerik:GridNumericColumn DataField="Rate" UniqueName="Rate" HeaderText="Rate" Visible="true"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N2}" />
                            <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" Visible="true"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N2}"/>
                       
                            <telerik:GridTemplateColumn UniqueName="DeliveryDetails" HeaderText="DeliveryDetails" HeaderStyle-Width="100px"  
                            SortExpression="DeliveryDetails" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                            <asp:LinkButton ID="lnkbtnDeliveryDetailsOrder" runat="server" Text='<%# Eval("DeliveryDetails") %>'
                            OnClick="lnkbtnDeliveryDetailsOrder_Click" ForeColor="Blue"></asp:LinkButton>
                            </ItemTemplate>
                            </telerik:GridTemplateColumn>

                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </telerik:RadToolTip>

            <%-- tool tip order details End--%>

            <%-- tool tip delivery details start--%>


            <telerik:RadToolTip ID="tltpDeliveryDetails" Position="TopCenter" Animation="Resize" runat="server"
                IsClientID="true" ManualClose="true" Skin="Web20" Width="800px" Height="450px"
                ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                <asp:Label ID="Label11" runat="server" Text="Delivery Details" Style="font-weight: bold; color: blue;margin-left: 341px;"></asp:Label>	

                <div style="border: 2px solid #a1a1a1; padding: 10px 40px; background-color: cornsilk; font-weight: bold; border-radius: 25px; margin-left: 40px; margin-right: 40px;width: 641px;margin-top:5px;">
                    <table>
                        <tr align="center">

                            <asp:Label ID="lbltltpheaderCustomerDeliveryDetails" runat="server" Text="DeliveryDetails" style="font-family: revert; font-size: 15px;font-weight: 500;color: blue;"></asp:Label>
                         
                        </tr>
                    </table>
                </div>
                <telerik:RadGrid ID="grdSaleOrderDeliveryDetail" runat="server" AutoGenerateColumns="false" SkinID="SalesDistribution_Grid_Without_Height"
                    TabIndex="-1" AllowMultiRowEdit="true" OnItemCreated="grdSaleOrderDeliveryDetail_ItemCreated" GridLines="Both">

                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="DeliveryDetail">
                        <Excel FileExtension="xls" />
                        <Pdf PageTitle="Report" Title="Report" />
                    </ExportSettings>
                    <MasterTableView CommandItemDisplay="Top">
                        <CommandItemTemplate>
                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                runat="server" />
                        </CommandItemTemplate>
                        <Columns>
                            <%--<telerik:GridBoundColumn DataField="OrderNo" UniqueName="OrderNo" HeaderText="Order No"
                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" Visible="false">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" Visible="false">
                            </telerik:GridBoundColumn>--%>
                            <telerik:GridDateTimeColumn DataField="InvoiceDate" UniqueName="InvoiceDate" HeaderText="Invoice Date" DataFormatString="{0:dd-MM-yyyy}"
                                DataType="System.DateTime" HeaderStyle-Width="60px" ReadOnly="true" />

                            <telerik:GridBoundColumn DataField="InvoiceNo" UniqueName="InvoiceNo" HeaderText="Invoice No"
                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true">
                            </telerik:GridBoundColumn>

                            <telerik:GridNumericColumn DataField="OrderUnit" UniqueName="OrderUnit" HeaderText="Order Unit"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}" />
                            <telerik:GridNumericColumn DataField="DeliveredUnit" UniqueName="DeliveredUnit" HeaderText="Delivered Unit"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}" />

                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </telerik:RadToolTip>


            <%-- tool tip delivery details start--%>


            <%-- tool tip delivery details Item start--%>

            <telerik:RadToolTip ID="tltpItemDeliveryDetail" Position="TopCenter" Animation="Resize" runat="server"
                IsClientID="true" ManualClose="true" Skin="Web20" Width="800px" Height="450px"
                ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">


                  <asp:Label ID="Label10" runat="server" Text="Item Delivery Detail" Style="font-weight: bold; color: blue;margin-left: 340px;"></asp:Label>
                 <div style="border: 2px solid #a1a1a1; padding: 10px 40px; background-color: cornsilk; font-weight: bold; border-radius: 25px; margin-left: 40px; margin-right: 40px;width: 656px;margin-top:5px;">
                    <table>
                        <tr align="center">

                          <asp:Label ID="lbltltpheaderItemDeliveryDetails" runat="server" Text="DeliveryDetails" style="font-family: revert; font-size: 15px;font-weight: 500;color: blue;"></asp:Label>
                         
                        </tr>
                    </table>
                </div> 

                 
            <%--    <div style="border: 2px solid #a1a1a1; padding: 10px 40px; background-color: cornsilk; font-weight: bold; border-radius: 25px; margin-left: 40px; margin-right: 40px;">
                    <table>
                        <tr align="center">

                            <td>
                                <label style="font-size: medium; color: blue; font: 20px; margin-left: 100px;">ORDER NO:</label>
                            </td>
                            <td>
                                <label style="font-size: medium;" id="Label4" runat="server">SoGL -2027</label></td>
                            <td>
                                <label style="width: 40px; margin-left: 11px;"></label>
                            </td>
                            <td>
                                <label style="font-size: medium; color: blue;">CUSTOMER:</label></td>
                            <td>
                                <label style="font-size: medium; font: 20px;" id="Label5" runat="server">Sujit shirke</label>
                            </td>
                              <td>
                                <label style="width: 40px; margin-left: 11px;"></label>
                            </td>
                            <td>
                                <label style="font-size: medium; color: blue;">Item:</label></td>
                            <td>
                                <label style="font-size: medium; font: 20px;" id="Label10" runat="server">Item</label>
                            </td>

                        </tr>
                    </table>
                </div>--%>
                <telerik:RadGrid ID="grdSaleOrderItemDeliveryDetail" runat="server" AutoGenerateColumns="false" SkinID="SalesDistribution_Grid_Without_Height"
                    TabIndex="-1" AllowMultiRowEdit="true" OnItemCreated="grdSaleOrderItemDeliveryDetail_ItemCreated" GridLines="Both">

                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="DeliveryDetailItem">
                        <Excel FileExtension="xls" />
                        <Pdf PageTitle="Report" Title="Report" />
                    </ExportSettings>
                    <MasterTableView CommandItemDisplay="Top">
                        <CommandItemTemplate>
                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                runat="server" />
                        </CommandItemTemplate>
                        <Columns>
                            <telerik:GridDateTimeColumn DataField="InvoiceDate" UniqueName="InvoiceDate" HeaderText="Invoice Date" DataFormatString="{0:dd-MM-yyyy}"
                                DataType="System.DateTime" HeaderStyle-Width="60px" ReadOnly="true" />

                            <telerik:GridBoundColumn DataField="InvoiceNo" UniqueName="InvoiceNo" HeaderText="Invoice No"
                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true">
                            </telerik:GridBoundColumn>

                            <telerik:GridNumericColumn DataField="OrderUnit" UniqueName="OrderUnit" HeaderText="Order Unit"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}"  />
                            <telerik:GridNumericColumn DataField="DeliveredUnit" UniqueName="DeliveredUnit" HeaderText="Delivered Unit"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}"  />

                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </telerik:RadToolTip>
            <%-- tool tip delivery details Item End--%>
        </div>
        <%-- Report by Item start--%>
        <div class="Control_Holder_Head" id="ItemReport" runat="server">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Item Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlSaleOrderItem" runat="server">
                    <table class="PanelTable">
                        <tr>
                              <%--AllowPaging="true" AllowCustomPaging="true" PageSize="10"--%>
                            <td>
                                <telerik:RadGrid ID="grdSaleOrderDashboardItem" runat="server" SkinID="SalesDistribution_Grid_Without_Height"
                                    Height="500px" OnPreRender="grdSaleOrderDashboardItem_PreRender"
                                    AllowPaging="false" AllowCustomPaging="false" 
                                    OnPageIndexChanged="grdSaleOrderDashboardItem_PageIndexChanged"
                                    ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                                    OnNeedDataSource="grdSaleOrderDashboardItem_NeedDataSource" GridLines="Both"
                                    OnItemCreated="grdSaleOrderDashboardItem_ItemCreated"
                                    OnItemDataBound="grdSaleOrderDashboardItem_ItemDataBound"
                                    ShowFooter="false" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">

                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" IgnorePaging="true" FileName="CouponDashboard">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" Width="100%" GridLines="Both">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="btnExportItem_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridNumericColumn DataField="SaleOrderID" UniqueName="SaleOrderID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                             <telerik:GridNumericColumn DataField="SaleOrderReferenceID" UniqueName="SaleOrderReferenceID" Visible="false"
                                                 NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="OU"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="OUID" UniqueName="OUID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />

                                            <%-- <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Transaction Number"
                                                HeaderStyle-Width="125px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                            </telerik:GridBoundColumn>--%>
                                            <telerik:GridTemplateColumn UniqueName="TransactionNumber" DataField="TransactionNumber" HeaderStyle-Width="100px" HeaderText="Transaction Number"
                                                HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTransactionNumber" runat="server" Text='<%# Eval("TransactionNumber")%>'
                                                        OnClick="lnkbtnTransactionNumber_Click" ForeColor="Blue"></asp:LinkButton>
                                                    <asp:HiddenField ID="TransactionNumber" runat="server" Value='<%# Eval("TransactionNumber")%>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate" HeaderText="Transaction Date"
                                                DataFormatString="{0:dd-MM-yyyy}"
                                                DataType="System.DateTime" HeaderStyle-Width="80px" Visible="true" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status"
                                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item"
                                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM" HeaderText="UOM"
                                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="OrderUnit" UniqueName="OrderUnit" HeaderText="Order Unit" Visible="true"
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N0}" />
                                            <telerik:GridNumericColumn DataField="DeliveredUnit" UniqueName="DeliveredUnit" HeaderText="Delivered Unit" Visible="true"
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N0}" />
                                            <telerik:GridNumericColumn DataField="BalanceUnit" UniqueName="BalanceUnit" HeaderText="Balance Unit" Visible="true"
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N0}"/>
                                            <telerik:GridNumericColumn DataField="ClosingStock" UniqueName="ClosingStock" HeaderText="Closing Stock" Visible="true"
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}"  />
                                            <telerik:GridNumericColumn DataField="Rate" UniqueName="Rate" HeaderText="Rate" Visible="true"
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"   DataFormatString="{0:N2}" />
                                            <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" Visible="true" 
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N2}" />                                           
                                            <telerik:GridTemplateColumn UniqueName="DeliveryDetails" HeaderText="DeliveryDetails" HeaderStyle-Width="100px"  
                                                SortExpression="DeliveryDetails" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnItemDeliveryDetails" runat="server" Text='<%# Eval("DeliveryDetails") %>'
                                                        OnClick="lnkbtnItemDeliveryDetails_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                              <telerik:GridBoundColumn DataField="IsFromMVC" UniqueName="IsFromMVC" HeaderText="Is From MVC"
                                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.Boolean" ReadOnly="true">
                                            </telerik:GridBoundColumn>

                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="false">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>


            </div>
            <table class="OperationButton_Table" border="0" style="display: none">
                <tr>
                    <td valign="middle" align="right">
                        <asp:Panel ID="Panel2" runat="server">
                            <asp:Button ID="Button1" runat="server" Text="Delete" CssClass="Operation_Button"
                                Width="45px" CommandName="Delete" TabIndex="9" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </div>
        <%-- Report by Item end--%>

       <%-- BackOrder Report start--%>
        <div class="Control_Holder_Head" id="BackOrderReport" runat="server">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label4" runat="server" Text="Back Order Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlBackOrderDashboard" runat="server">
                    <table class="PanelTable">
                        <tr>
                             <%--AllowPaging="true" AllowCustomPaging="true" PageSize="10"remove--%>
                            <td>
                                <telerik:RadGrid ID="grdBackOrderDashboard" runat="server" SkinID="SalesDistribution_Grid_Without_Height"
                                    Height="500px" OnPreRender="grdBackOrderDashboard_PreRender"
                                    AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdBackOrderDashboard_PageIndexChanged"
                                    ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                                    OnNeedDataSource="grdBackOrderDashboard_NeedDataSource" GridLines="Both"
                                    OnItemCreated="grdBackOrderDashboard_ItemCreated"
                                    OnItemDataBound="grdBackOrderDashboard_ItemDataBound"
                                    ShowFooter="false" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">

                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" IgnorePaging="true" FileName="CouponDashboard">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" Width="100%" GridLines="Both">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="btnBackOrderDashboardExport_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                             <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="OU"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridNumericColumn DataField="OUID" UniqueName="OUID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                             <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item"
                                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="true">
                                            </telerik:GridBoundColumn>
                                               <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM" HeaderText="UOM"
                                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false" Visible="true">
                                            </telerik:GridBoundColumn>

                                              <telerik:GridNumericColumn DataField="OrderUnit" UniqueName="OrderUnit" HeaderText="Order Unit" Visible="true"
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N0}" />
                                            <telerik:GridNumericColumn DataField="DeliveredUnit" UniqueName="DeliveredUnit" HeaderText="Delivered Unit" Visible="true"
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N0}" />
                                            <telerik:GridNumericColumn DataField="BalanceUnit" UniqueName="BalanceUnit" HeaderText="Balance Unit" Visible="true"
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N0}"/>
                                            <telerik:GridNumericColumn DataField="ClosingStock" UniqueName="ClosingStock" HeaderText="Closing Stock" Visible="true"
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}"  />
                                             <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />

                                             <telerik:GridNumericColumn DataField="BackOrderQuantity" UniqueName="BackOrderQuantity" HeaderText="Back Order Qty" Visible="true"
                                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N2}"  />

                                            
                                            <telerik:GridTemplateColumn UniqueName="DeliveryDetails" HeaderText="Back Order Details" HeaderStyle-Width="100px"  
                                                SortExpression="DeliveryDetails" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnBackOrderDeliveryDetails" runat="server" Text='<%# Eval("DeliveryDetails") %>'
                                                        OnClick="lnkbtnBackOrderDeliveryDetails_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                             <telerik:GridBoundColumn DataField="IsFromMVC" UniqueName="IsFromMVC" HeaderText="Is From MVC"
                                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.Boolean" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                             

                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="false">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>


            </div>
            <table class="OperationButton_Table" border="0" style="display: none">
                <tr>
                    <td valign="middle" align="right">
                        <asp:Panel ID="Panel3" runat="server">
                            <asp:Button ID="Button2" runat="server" Text="Delete" CssClass="Operation_Button"
                                Width="45px" CommandName="Delete" TabIndex="9" />
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </div>
         <%-- BackOrder Report end--%>


         <%-- tool tip   BackOrder Report delivery details start--%>


          

          <telerik:RadToolTip ID="tltpBackOrderDeliveryDetails" Position="TopCenter" Animation="Resize" runat="server"
                IsClientID="true" ManualClose="true" Skin="Web20" Width="1200px" Height="450px"
                ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                <asp:Label ID="Label5" runat="server" Text="Back Order Detail Information" Style="font-weight: bold; color: blue;margin-left: 460px;"></asp:Label>

               <div style="border: 2px solid #a1a1a1; padding: 10px 40px; background-color: cornsilk; font-weight: bold; border-radius: 25px; margin-left: 40px; margin-right: 40px;width: 1008px;margin-top:5px;">
                    <table>
                        <tr align="center">

                              <asp:Label ID="tltpBackOrderHeader" runat="server" Text="DeliveryDetails" style="font-family: revert; font-size: 15px;font-weight: 500;color: blue;"></asp:Label>
                         
                        </tr>
                    </table>
                </div> 

               <%-- <div style="border: 2px solid #a1a1a1; padding: 10px 40px; background-color: cornsilk; font-weight: bold; border-radius: 25px; margin-left: 250px; margin-right: 40px;width: 641px;margin-top:5px;">
                    <table>
                        <tr align="center">
                             	 
                            <asp:Label ID="tltpBackOrderHeader" runat="server" Text="DeliveryDetails" style="font-family: revert; font-size: 15px;font-weight: 500;color: blue;"></asp:Label>
                         

                        </tr>
                    </table>
                </div>--%>
                <telerik:RadGrid ID="grdBackOrderDeliveryDetail" runat="server" AutoGenerateColumns="false" SkinID="SalesDistribution_Grid_Without_Height"
                    TabIndex="-1" AllowMultiRowEdit="true" OnItemCreated="grdBackOrderDeliveryDetail_ItemCreated" GridLines="Both" OnItemCommand="grdBackOrderDeliveryDetail_ItemCommand"
                    >

                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="BackOrderDeliveryDetail">
                        <Excel FileExtension="xls" />
                        <Pdf PageTitle="Report" Title="Report" />
                    </ExportSettings>
                    <MasterTableView CommandItemDisplay="Top">
                        <CommandItemTemplate>
                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                runat="server" />
                        </CommandItemTemplate>
                        <Columns>

                            <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="OU"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true">
                            </telerik:GridBoundColumn>
                           <%--  <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Transaction Number"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true">
                            </telerik:GridBoundColumn>--%>
                             <telerik:GridBoundColumn DataField="InvoiceNo" UniqueName="InvoiceNo" HeaderText="Invoice No"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true">
                            </telerik:GridBoundColumn>
                             <telerik:GridTemplateColumn UniqueName="InvoiceNo" DataField="InvoiceNo" HeaderStyle-Width="100px" HeaderText="Transaction Number"
                                                HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTransactionNumber" runat="server" Text='<%# Eval("InvoiceNo")%>'
                                                        OnClick="lnkbtnTransactionNumber_Click" ForeColor="Blue"></asp:LinkButton>
                                                    <asp:HiddenField ID="InvoiceNo" runat="server" Value='<%# Eval("InvoiceNo")%>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                              <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                               <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                             <telerik:GridNumericColumn DataField="OUID" UniqueName="OUID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                               <telerik:GridNumericColumn DataField="SaleOrderReferenceID" UniqueName="SaleOrderReferenceID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                             <telerik:GridNumericColumn DataField="SaleOrderID" UniqueName="SaleOrderID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                            <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate" HeaderText="Transaction Date" DataFormatString="{0:dd-MM-yyyy}"
                                DataType="System.DateTime" HeaderStyle-Width="100px" ReadOnly="true" />

                            <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true">
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true">
                            </telerik:GridBoundColumn>

                             <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM" HeaderText="UOM"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.String" ReadOnly="true">
                            </telerik:GridBoundColumn>

                            <telerik:GridNumericColumn DataField="OrderUnit" UniqueName="OrderUnit" HeaderText="Order Unit"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}" />
                            <telerik:GridNumericColumn DataField="DeliveredUnit" UniqueName="DeliveredUnit" HeaderText="Delivered Unit"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}" />

                              <telerik:GridNumericColumn DataField="BalanceUnit" UniqueName="BalanceUnit" HeaderText="Balance Unit"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px"  DataFormatString="{0:N0}" />

                             <telerik:GridNumericColumn DataField="ClosingStock" UniqueName="ClosingStock" Visible="true"
                                                NumericType="Number" DataType="System.Int32"  DataFormatString="{0:N2}" />
                             <telerik:GridNumericColumn DataField="Rate" UniqueName="Rate" HeaderText="Rate" Visible="true"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N2}" />
                            <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" Visible="true"
                                NumericType="Number" DataType="System.Int32" HeaderStyle-Width="70px" DataFormatString="{0:N2}"/>
                            <telerik:GridTemplateColumn UniqueName="DeliveryDetails" HeaderText="DeliveryDetails" HeaderStyle-Width="100px"
                                SortExpression="DeliveryDetails" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnDeliveryDetailsBackOrder" runat="server" Text="DeliveryDetails"
                                        OnClick="lnkbtnDeliveryDetailsBackOrder_Click" ForeColor="Blue"></asp:LinkButton>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                             <telerik:GridBoundColumn DataField="IsFromMVC" UniqueName="IsFromMVC" HeaderText="Is From MVC"
                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataType="System.Boolean" ReadOnly="true">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </telerik:RadToolTip>
            <%-- tool tip BackOrder Report  delivery details start--%>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
    </form>
</body>
</html>
