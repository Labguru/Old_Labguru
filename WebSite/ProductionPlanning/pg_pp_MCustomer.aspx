<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MCustomer.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MCustomer" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
<%-- <%Ruprsh%>--%>
    <%--<script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>--%>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

     <style type="text/css">
        .validation   
        {
            color:Black;
            font-family:Tahoma;
            font-size:11px;
            font-weight:bold;
        }
    </style>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            //Added by Neha
            function Open_PP_TDocuments(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_Documents.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }


            function Open_PP_CustomerConfig(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_MCustomer_Configuration.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }

            function Open_PP_CustomerTransfer(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_MCustomerTransfer.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }


            function Open_PP_CustomerDiscount(varCustomerID, varCustomerCode, varCustomerDescription) {
                
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_MCustomer_DiscountType_Mapping.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }
            
            function Open_PP_CustomerProductMapping(varCustomerID, varCustomerCode, varCustomerDescription) {

                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/PP_MCustomer_ProductMapping.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }

            function Open_PP_CustomerDefaultProductMapping(varCustomerID, varCustomerCode, varCustomerDescription) {

                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/PP_MCustomer_DefaultProductMapping.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }

            

            //Added By Rupesh        
            function Open_BDE_DeliveryBoy_Mapping(varCustomerID, varCustomerCode, varCustomerDescription) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_MCustomer_BDE_DeliveryBoy_Mapping.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }

            //function Open_CreditCardAndeChecks(varCustomerID, varCustomerCode, varCustomerDescription) {
            //    var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_PP_MCustomer_CreditCardAndeChecks.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
            //    oWnd.Center();
            //    ClientShow(oWnd);
            //}


            //Added By Rupesh        
            function Open_Face_bow_Fag_Customer(varCustomerID, varCustomerCode, varCustomerDescription) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/PP_MCustomer_FaceBow.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }
            function Open_CustomerPricelistMapping(varCustomerID, varCustomerCode, varCustomerDescription) {
                var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning1/pg_PP_MCustomer_Price_List_Mapping.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }

            function Open_OpeningBalanceDocument_New(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) { var oWnd = GetRadWindow().get_windowManager().open("MaterialManagement/pg_mm_TOpeningBalanceDocument.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_OpeningBalanceDocument"); ClientShow(oWnd); }

            function Open_CreditCardAndeChecks(varCustomerID, varCustomerCode, varCustomerDescription) {

                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_PP_MCustomer_CreditCardAndeChecks.aspx?ModuleID=" + varCustomerID + "&Code=" + varCustomerCode + "&Description=" + varCustomerDescription, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);

            }
            //Neha
            //function Open_UpdateShipmentRate() {
            //    debugger;
            //    var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_UpdateShipmentRate.aspx", "rdWinLinkPage");
            //    oWnd.Center();
            //    ClientShow(oWnd);
            //}

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMCustomer" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <%--------------------------------------ajax starts here---------------------------------------------------------%>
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
                        <telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnCustomerPricelistMapping" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnCustomerPricelistMapping" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnCustomerPricelistMapping" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRating" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPaymentCategory" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRating" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRating" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRating" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkIsgroupcustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCompanycode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbGroupCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProspectCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProspectID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProspectCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProspect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProspectCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProspectID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProspectCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProspect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkQCSet">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfQC" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtQCCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnQC" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPreferedEmailID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnCustomerPricelistMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnPasswordVerification" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnCustomerPricelistMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnPasswordVerification" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtParentCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfParentCustomerId" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnParentCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfParentCustomerId" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtParentCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerAreacode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerAreaID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerAreacode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerAreadescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerAreacode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerAreaID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerAreacode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerAreadescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerContactProfileCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerContactProfileID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerContactProfileCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerContactProfile" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerContactProfileCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerContactProfileID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerContactProfileCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerContactProfile" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTeethNumberingSystemCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfTeethNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTeethNumberingSystemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTeethNumberingSystemDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnTeethNumberingSystem">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfTeethNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTeethNumberingSystemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTeethNumberingSystemDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtQCCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfQC" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtQCCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtQCDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnQC">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfQC" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtQCCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtQCDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPayTermCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPayTerm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPayTerm">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPayTerm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayTermDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtGroupTCDCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnGroupTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfGroupTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerStatementNoteCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerStatementNote" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerStatementNoteCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerStatementNoteDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerStatementNote">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerStatementNote" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerStatementNoteCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerStatementNoteDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmergencyGroupTCDCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmergencyGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmergencyGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmergencyGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmergencyGroupTCDCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmergencyGroupTCDID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmergencyGroupTCDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmergencyGroupTCDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPriceListCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPriceList">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCreditcode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCreditID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCreditlimit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCreditcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCredit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtncredit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCreditID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCreditlimit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCreditcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCredit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDefaultProduct">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDefaultProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDefaultProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProduct">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDefaultProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDefaultProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtJobPreference">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfJobPreference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobPreferenceInEditMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobPreference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobPreferenceDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnJobPreference">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfJobPreference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobPreferenceInEditMode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobPreference" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobPreferenceDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDownLoadInformationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDownLoadInformationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDownLoadInformationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDownLoadInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDownLoadInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfDownLoadInformationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDownLoadInformationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDownLoadInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCompanycode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanycode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmdCompanyOU" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCompany">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanycode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkOverruleCreditCheck">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="chkOverruleCreditCheck" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblOverruleReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOverruleReason" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkShippingChargeApply">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="chkRateFix" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbShipmentRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRatePerShipment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkRateFix">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="chkRateFix" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbShipmentRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRatePerShipment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkConvenienceFeeApply">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="chkConvenienceFeeApply" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtConvenienceFee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtConvenienceFeeCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtReferencePriceListCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfReferencePriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferencePriceListCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferencePriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnReferencePriceList">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfReferencePriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferencePriceListCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferencePriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNatureOfBusiness">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblUploadScanDocBasedOn" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblTeethNumberingSystemCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPriceListCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtReferencePriceListCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPriceListDescription" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfPriceList" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="cmbUploadScanDocBasedOn" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfTeethNumberingSystem" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtTeethNumberingSystemCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtTeethNumberingSystemDescription" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="txtCustomerAccountDefinationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerAccountDefinationID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerAccountDefinationCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerAccountDefination" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingType" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblCustomerCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerAccountDefination">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCustomerAccountDefination" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerAccountDefinationID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerAccountDefinationCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerAccountDefination" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingType" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblCustomerCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <%--rupesh--%>
                <telerik:AjaxSetting AjaxControlID="btnPasswordVerification">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpPasswordVerification" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerAccountGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerAccountGroup" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerAccountGroupCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerAccountGroup" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingType" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblCustomerCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerAccountGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCustomerAccountGroup" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerAccountGroup" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerAccountGroupCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerAccountGroup" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfNumberingSystemID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtNumberingType" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="lblCustomerCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerGroupID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerGroupCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerGroup" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCustomerGroup" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerGroupID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerGroupCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerGroup" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerCategoryID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerCategoryCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerCategory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCategory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="imgbtnCustomerCategory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCustomerCategoryID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerCategoryCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtCustomerCategory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtBDCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBDID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnBD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBDID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSource">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbEvents" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblBD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBDCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnBD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBDDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbEvents" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReference" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCurrency">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferencePriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferencePriceListCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReferencePriceListDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="RadRating">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblRating" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="RadRating">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="clearRating" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="clearRating">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tblNOB" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadRating" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRating" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPreferedEmailID">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtPreferedEmailID" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="chkcustomizedPricelist">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnCustomerPricelistMapping" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkcustomizedPricelist" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btn_SubmitPassword">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDefaultOU">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbDefaultOU" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkCreateCustomerUser">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblCustomerUserRolePortal" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="lblCustomerUserRoleMobileApp" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerUserRoleMobileApp" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbCustomerUserRolePortal" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMobileNO" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="lblEmailID" UpdatePanelRenderMode="Inline" />
                        
                      
                    </UpdatedControls>
                </telerik:AjaxSetting>
                

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <%----------------------------------ajax ends here----------------------------------------------------%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER INFORMATION" SkinID="ScreenInformation"
                        class="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>

        <%--<div>
    <asp:FileUpload ID="fileuploader" runat="server" AllowMultiple="true" />
    <asp:Button runat="server" ID="uploadedFile" Text="Upload" OnClick="uploadedFile_Click" />
    <asp:Label ID="listofuploadedfiles" runat="server" />
    </div>--%>

        <%--tabs start here--%>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomerInformation" runat="server">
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
                                <asp:Label ID="lblCustomerAccountGroupCode" runat="server" Text="Cust. a/c group"
                                    SkinID="RequiredField" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtCustomerAccountGroupCode"
                                    runat="server" AutoPostBack="true" OnTextChanged="txtCustomerAccountGroupCode_TextChanged"
                                    TabIndex="1" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerAccountGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerAccountGroup_Click" TabIndex="-1" Visible="false" />
                                <asp:HiddenField ID="hdfCustomerAccountGroup" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly" ID="txtCustomerAccountGroup"
                                    runat="server" TabIndex="-1" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSource" runat="server" Text="Source" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbSource" runat="server" TabIndex="1" DropDownWidth="100px"
                                    OnSelectedIndexChanged="cmbSource_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblBD" runat="server" Text="B.D.E" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbEvents" runat="server" TabIndex="2" DropDownWidth="100px"
                                    Visible="false">
                                </telerik:RadComboBox>

                                <telerik:RadTextBox ID="txtBDCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtBDCode_TextChanged" TabIndex="3" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnBD" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnBD_Click" TabIndex="-1" Visible="false" />
                                <asp:HiddenField ID="hdfBDID" runat="server" />

                                <telerik:RadTextBox ID="txtReference" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="4" Visible="false">
                                </telerik:RadTextBox>
                            </td>

                            <td colspan="2">
                                <telerik:RadTextBox ID="txtBDDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDefaultOuD" runat="server" Text="Default OU" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDefaultOU" runat="server" TabIndex="5" DropDownWidth="150px">
                                </telerik:RadComboBox>
                            </td>
                        </tr>

                        <tr>

                            <td colspan="2">
                                <asp:CheckBox ID="chkCreateCustomerUser" Text="Create Customer User" runat="server"
                                    AutoPostBack="true" OnCheckedChanged="chkCreateCustomerUser_CheckedChanged"
                                    TabIndex="6" />
                            </td>

                            <td>
                                <asp:Label ID="lblCustomerUserRolePortal" runat="server" Text="User Role (Portal)" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomerUserRolePortal" runat="server" TabIndex="7" DropDownWidth="150px">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerUserRoleMobileApp" runat="server" Text="User Role (MobileApp)" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomerUserRoleMobileApp" runat="server" TabIndex="8" DropDownWidth="150px">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblMobileNO" runat="server" Text="Mobile No" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox runat="server" ID="txtMobileNo"
                                    SkinID="Pages_Text_Mid" MaxLength="10" NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator=""
                                    TabIndex="9" OnTextChanged="txtMobileNo_TextChanged" AutoPostBack="true">
                                </telerik:RadNumericTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblEmailID" runat="server" Text="Email ID" ></asp:Label>
                            </td>
                            <td>

                                <telerik:RadTextBox ID="txtEmailID" runat="server"
                                    SkinID="Pages_Text_Mid" AutoCompleteType="Disabled" OnTextChanged="txtEmailID_TextChanged"
                                    TabIndex="10" AutoPostBack="true">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="CustTypeLabel" runat="server" Text="Customer Type"></asp:Label>                                
                            </td>
                            <td>
                                 <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustType" runat="server" DropDownWidth="150px">
                                     <Items>
                                         <telerik:RadComboBoxItem Text="Prospect" Value="Prospect" />
                                         <telerik:RadComboBoxItem Text="Active" Value="Active" />
                                     </Items>
                                </telerik:RadComboBox>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblProspect" runat="server" Text="Copy From" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtProspectCode"
                                    OnTextChanged="txtProspectCode_TextChanged" AutoPostBack="true" runat="server" Visible="false"
                                    TabIndex="11">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnProspectCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnProspectCode_Click" TabIndex="-1" Visible="false" />
                                <asp:HiddenField ID="hdfProspectID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly" ID="txtProspect"
                                    runat="server" TabIndex="-1" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr style="display: none;">

                            <%--<td>
                                <asp:Label ID="lblCustomerCustomerAccountDefinationCode" runat="server" Text="Cust. a/c group"
                                    SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Withoutwidth" ID="txtCustomerAccountDefinationCode" Width="142px"
                                    runat="server" OnTextChanged="txtCustomerAccountDefinationCode_TextChanged"
                                    AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerAccountDefination" runat="server"
                                    ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerAccountDefination_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="288px"
                                    ID="txtCustomerAccountDefination"
                                    runat="server" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerAccountDefinationID" runat="server" />
                            </td>--%>
                        </tr>
                        <tr style="display: none;">
                            <td>
                                <asp:Label ID="lblCustomerGroup" runat="server" Text="Customer group"
                                    SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtCustomerGroupCode"
                                    runat="server" OnTextChanged="txtCustomerGroupCode_TextChanged" AutoPostBack="true"
                                    AutoCompleteType="Disabled" TabIndex="12">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnCustomerGroup_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" ID="txtCustomerGroup"
                                    TabIndex="-1" AutoCompleteType="Disabled" runat="server">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerGroupID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerCategory" runat="server" Text="Customer category"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCategoryCode" runat="server" SkinID="Pages_Text_Mid"
                                    TabIndex="13" OnTextChanged="txtCustomerCategoryCode_TextChanged" AutoPostBack="true"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerCategory" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerCategory_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerCategory" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="260px"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerCategoryID" runat="server" />
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblNatureOfBusiness" runat="server" Text="Nature of business"
                                    SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNatureOfBusiness" runat="server" OnSelectedIndexChanged="cmbNatureOfBusiness_SelectedIndexChanged"
                                    SkinID="Pages_Combo" TabIndex="14" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Withoutwidth" ID="txtCustomerCode"
                                    runat="server" TabIndex="15" Width="143px">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCode_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCode" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerName" runat="server" Text="Cust. name" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Withoutwidth" ID="txtCustomerName" Width="462px"
                                    runat="server" TabIndex="16">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblParentCustomerCode" runat="server" Text="Parent cust."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtParentCustomerCode"
                                    OnTextChanged="txtParentCustomerCode_TextChanged" runat="server" AutoPostBack="True"
                                    TabIndex="17">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnParentCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnParentCustomer_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly" ID="txtParentCustomerDescription"
                                    runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfParentCustomerId" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerArea" runat="server" Text="Cust. area" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtCustomerAreacode"
                                    OnTextChanged="txtCustomerAreacode_TextChanged" runat="server" AutoPostBack="true"
                                    TabIndex="18">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerAreacode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerAreacode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_Mid"
                                    ID="txtCustomerAreadescription" runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerAreaID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblLanguage" runat="server" Text="Language" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbLanguage" runat="server" TabIndex="19">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    TabIndex="20" DropDownWidth="250px" HighlightTemplatedItems="true" Width="145px" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbCurrency_SelectedIndexChanged">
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
                                <asp:Label ID="lblCustomerCompany" runat="server" Text="Legacy Code" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtCustomerCompany"
                                    runat="server" TabIndex="21">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPriceListCode" runat="server" Text="Price list"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtPriceListCode"
                                    runat="server" AutoPostBack="True" OnTextChanged="txtPriceListCode_TextChanged"
                                    TabIndex="22">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnPriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnPriceList_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_Mid"
                                    ID="txtPriceListDescription" runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfPriceList" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblReferencePriceListCode" runat="server" Text="Grp Customer Price list"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtReferencePriceListCode"
                                    runat="server" AutoPostBack="True" OnTextChanged="txtReferencePriceListCode_TextChanged"
                                    TabIndex="23">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnReferencePriceList" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnReferencePriceList_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_Mid"
                                    ID="txtReferencePriceListDescription" runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfReferencePriceList" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCredit" runat="server" Text="Credit Limit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtCreditcode"
                                    OnTextChanged="txtCredit_TextChanged" runat="server" AutoPostBack="True" TabIndex="24">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtncredit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtncredit_Click" TabIndex="-1" />
                                <%--<asp:RequiredFieldValidator ID="rqfvParentCustomer" runat="server" ControlToValidate="txtCredit"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly" ID="txtCredit"
                                    runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCreditID" runat="server" />
                                <asp:HiddenField ID="hdfCreditlimit" runat="server" />
                            </td>
                            <td>

                                <asp:Label ID="Label2" runat="server" Text="Customized PriceList ?"></asp:Label>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkcustomizedPricelist" runat="server"
                                    AutoPostBack="false"
                                    TabIndex="25" />
                            </td>
                            <td></td>
                            <td></td>
                            <td colspan="2"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPayTermCode" runat="server" Text="Credit Term"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtPayTermCode"
                                    runat="server" AutoPostBack="True" OnTextChanged="txtPayTermCode_TextChanged"
                                    TabIndex="26">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnPayTerm" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnPayTerm_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly" ID="txtPayTermDescription"
                                    runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfPayTerm" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblGroupTCDCode" runat="server" Text="Group TCD"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtGroupTCDCode"
                                    runat="server" AutoPostBack="True" OnTextChanged="txtGroupTCDCode_TextChanged"
                                    TabIndex="27">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnGroupTCD" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnGroupTCD_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_Mid"
                                    ID="txtGroupTCDDescription" runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfGroupTCD" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblEmergencyGroupTCD" runat="server" Text="Emer. grp. TCD"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtEmergencyGroupTCDCode"
                                    runat="server" AutoPostBack="True" OnTextChanged="txtEmergencyGroupTCDCode_TextChanged"
                                    TabIndex="28">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnEmergencyGroupTCDCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnEmergencyGroupTCDCode_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly" ID="txtEmergencyGroupTCDDescription"
                                    TabIndex="-1" runat="server">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfEmergencyGroupTCDID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerStatementNoteCode" runat="server" Text="Cust. stmt. note"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtCustomerStatementNoteCode"
                                    runat="server" AutoPostBack="True" OnTextChanged="txtCustomerStatementNoteCode_TextChanged"
                                    TabIndex="29">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerStatementNote" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerStatementNote_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_Mid"
                                    ID="txtCustomerStatementNoteDescription" runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerStatementNote" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPreferedEmailAddress" runat="server" Text="Preferred email ID"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtPreferedEmailID"
                                    runat="server" TabIndex="30" OnTextChanged="txtPreferedEmailID_TextChanged">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerWinDate" runat="server" Text="Cust. win date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpCustomerWinDate" runat="server"
                                    TabIndex="31">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerContactProfile" runat="server" Text="Cust. contact profile"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtCustomerContactProfileCode"
                                    AutoPostBack="true" runat="server" TabIndex="32" OnTextChanged="txtCustomerContactProfileCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerContactProfileCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnCustomerContactProfileCode_Click" />
                                <asp:HiddenField ID="hdfCustomerContactProfileID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_Mid" ID="txtCustomerContactProfile"
                                    runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:CheckBox ID="chkIsgroupcustomer" runat="server" Text="Is group customer" AutoPostBack="true"
                                    OnCheckedChanged="chkIsgroupcustomer_CheckedChanged" TabIndex="33" />
                            </td>
                            <td>
                                <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Withoutwidth"
                                    ID="txtCompanycode" Width="143px" AutoPostBack="true" runat="server" TabIndex="34"
                                    OnTextChanged="txtCompanycode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCompany" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnCompany_Click" />
                                <asp:HiddenField ID="hdfCompanyID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCompanyOU" runat="server" Text="Company OU"></asp:Label>
                      

                                </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    ID="txtCompany" runat="server" TabIndex="-1" Width="287px" visible="false">
                                </telerik:RadTextBox>

                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmdCompanyOU" runat="server" TabIndex="5" DropDownWidth="150px">
                                </telerik:RadComboBox>



                            </td>

                             <%--<td>
                                <asp:Label ID="Label8" runat="server" Text="Cust. win date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="RadDatePicker1" runat="server"
                                    TabIndex="31">
                                </telerik:RadDatePicker>
                            </td>--%>

                            <td>
                                <asp:Label ID="Label4" runat="server" Text="Group Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbGroupCustomer" runat="server" TabIndex="35" DropDownWidth="200px">
                                </telerik:RadComboBox>
                            </td>

                            <td style="display: none">
                                <asp:Label ID="lblEmployeeWorkinghr" runat="server" Text="preferred Calling Time"></asp:Label>
                            </td>
                            <td style="display: none">
                                <telerik:RadTimePicker ID="dtpPreferCallingTime" runat="server" SkinID="Pages_DTP" TabIndex="36"
                                    DateInput-MinDate="1/1/1900 12:00:00 AM">
                                    <%--  <DateInput DateFormat="HH:mm:ss" runat="server"></DateInput>--%>
                                </telerik:RadTimePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Withoutwidth" Width="455px"
                                    Height="14px" ID="txtRemark" runat="server" TabIndex="37">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkOverruleCreditCheck" Text="Deactivate" runat="server"
                                    AutoPostBack="true" OnCheckedChanged="chkOverruleCreditCheck_CheckedChanged"
                                    TabIndex="38" />
                            </td>
                            <td>
                                <asp:Label ID="lblOverruleReason" runat="server" Text="Reason for deactivate"></asp:Label>
                            </td>
                            <td colspan="1">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Withoutwidth"
                                    ID="txtOverruleReason" TabIndex="39" runat="server" Width="157px">
                                </telerik:RadTextBox>
                            </td>

                        </tr>

                    </table>
                </asp:Panel>
                <%--********************************Section for new business--%>
                <asp:Panel ID="tblNOB" runat="server">
                    <table class="PanelTable" border="0" id="tblNOB1" runat="server">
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
                                <asp:Label ID="lblUploadScanDocBasedOn" runat="server" Text="Upload scan doc based on"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbUploadScanDocBasedOn" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="160px" TabIndex="40">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblTeethNumberingSystemCode" runat="server" Text="Teeth no. sys."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Withoutwidth" ID="txtTeethNumberingSystemCode" Width="143px"
                                    runat="server" AutoPostBack="True" OnTextChanged="txtTeethNumberingSystemCode_TextChanged"
                                    TabIndex="41">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnTeethNumberingSystem" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnTeethNumberingSystem_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="287px"
                                    ID="txtTeethNumberingSystemDescription" TabIndex="-1" runat="server">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfTeethNumberingSystem" runat="server" />
                            </td>
                            <td colspan="2">
                                <asp:CheckBox ID="chkPrintDeliveryChallan" runat="server" Text="Print 0 value challan" Enabled="false"
                                    TabIndex="42" />
                                <asp:CheckBox ID="ChkPOD" runat="server" Text="POD Print" Checked="true"
                                    TabIndex="43" />
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblJobPreference" runat="server" Text="Job preference" />
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtJobPreference"
                                    AutoPostBack="true" runat="server" TabIndex="44" OnTextChanged="txtJobPreference__TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnJobPreference" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnJobPreference_Click" />
                                <asp:HiddenField ID="hdfJobPreference" runat="server" />
                                <asp:HiddenField ID="hdfJobPreferenceInEditMode" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly"
                                    ID="txtJobPreferenceDescription" runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDownloadInformation" runat="server" Text="Download temp."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtDownLoadInformationCode"
                                    AutoPostBack="true" runat="server" TabIndex="45" OnTextChanged="txtDownLoadInformationCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDownLoadInformation" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnDownLoadInformation_Click" />
                                <asp:HiddenField ID="hdfDownLoadInformationID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="265px"
                                    ID="txtDownLoadInformation" runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDefaultProduct" runat="server" Text="Default product"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtDefaultProduct"
                                    AutoPostBack="true" runat="server" TabIndex="46" OnTextChanged="txtDefaultProduct_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnProduct" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnProduct_Click" />
                                <asp:HiddenField ID="hdfDefaultProduct" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly" ID="txtProductDescription"
                                    runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkQCSet" runat="server" Text="QC Preference code" AutoPostBack="true"
                                    OnCheckedChanged="chkQCSet_CheckedChanged" TabIndex="47" />
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtQCCode"
                                    AutoPostBack="true" runat="server" OnTextChanged="txtQCCode_TextChanged" TabIndex="48">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnQC" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnQC_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfQC" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="265px"
                                    ID="txtQCDescription" runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:CheckBox ID="chkShippingChargeApply" runat="server" Text="Ship Charge Apply?"
                                    TabIndex="49" OnCheckedChanged="chkShippingChargeApply_CheckedChanged" AutoPostBack="true" />
                            </td>
                            <td align="left">
                                <asp:CheckBox ID="chkRateFix" runat="server" Text="Is Shipping Rate Fix?" TabIndex="50"
                                    OnCheckedChanged="chkRateFix_CheckedChanged" AutoPostBack="true" />
                            </td>
                            <td>
                                <asp:Label ID="lblRatePerShipment" runat="server" Text="Shipment Rate"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtRatePerShipment" runat="server" SkinID="Pages_Text_Mid_WithoutWidth"
                                    MinValue="0" NumberFormat-DecimalDigits="2" EnabledStyle-HorizontalAlign="Right"
                                    TabIndex="51" Enabled="false" Width="142px">
                                </telerik:RadNumericTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblShipmentRate" runat="server" Text="Shipment Rate Sheet"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbShipmentRate" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    AllowCustomText="false" Filter="None" TabIndex="52" DropDownWidth="200px" HighlightTemplatedItems="true"
                                    Width="150px" Enabled="false">
                                    <HeaderTemplate>
                                        <table>
                                            <tr>
                                                <td style="width: 100px; text-align: left;">
                                                    <asp:Label ID="lblCodeCap" runat="server" Text="Code"></asp:Label>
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
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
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
                                <asp:CheckBox ID="chkBlockDelivery" runat="server" Text="Block Delivery"
                                    TabIndex="53" AutoPostBack="true" />
                            </td>
                            <td>
                                <asp:CheckBox ID="ChkBlockCSI" runat="server" Text="Block CSI"
                                    TabIndex="54" AutoPostBack="true" />
                            </td>

                            <td style="display: none">
                                <asp:Label ID="lblNoOfShipments" runat="server" Text="No. of Shipments"></asp:Label>
                            </td>
                            <td style="display: none">
                                <telerik:RadNumericTextBox ID="txtNoOfShipments" runat="server" SkinID="Pages_Text_Mid"
                                    MinValue="0" NumberFormat-DecimalDigits="0" EnabledStyle-HorizontalAlign="Right"
                                    TabIndex="55" Enabled="false">
                                </telerik:RadNumericTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:CheckBox ID="chkConvenienceFeeApply" runat="server" Text="Convenience Fee Apply?"
                                    TabIndex="56" OnCheckedChanged="chkConvenienceFeeApply_CheckedChanged" AutoPostBack="true" />
                            </td>
                            <td>
                                <asp:Label ID="lblConvenienceFee" runat="server" Text="Convenience Fee"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtConvenienceFee" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="142px"
                                    MinValue="0" NumberFormat-DecimalDigits="2" EnabledStyle-HorizontalAlign="Right"
                                    TabIndex="57" Enabled="false">
                                </telerik:RadNumericTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblConvenienceFeeCriteria" runat="server" Text="Minimum No. of Case"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtConvenienceFeeCriteria" runat="server" SkinID="Pages_Text_Mid"
                                    MinValue="0" NumberFormat-DecimalDigits="2" EnabledStyle-HorizontalAlign="Right" MaxValue="100"
                                    TabIndex="58" Enabled="false">
                                </telerik:RadNumericTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblAccount" runat="server" Text="Account Group"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbAccount" runat="server" SkinID="Pages_Combo" Filter="Contains"
                                    TabIndex="59">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>

                            <td>
                                <asp:Label ID="lblShippingDetails" runat="server" Text="Shipping details"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Withoutwidth" Height="14px" Width="455px"
                                    ID="txtShippingDetails" TabIndex="60" runat="server">
                                </telerik:RadTextBox>
                            </td>

                            <td>
                                <asp:Label ID="lblShipmentType" runat="server" Text="Shipment Type"></asp:Label>
                            </td>
                            <%--<td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="CmbShipmentType" runat="server" TabIndex="61" AutoPostBack="true">
                                    <Items>                                        <telerik:RadComboBoxItem Value="0" Text="" Selected="true" />
                                        <telerik:RadComboBoxItem Value="1" Text="G - Ground" />
                                        <telerik:RadComboBoxItem Value="2" Text="E - Express 2-Day" />
                                        <telerik:RadComboBoxItem Value="3" Text="L - local" />
										<telerik:RadComboBoxItem Value="4" Text="R - RMP-Network" />
										<telerik:RadComboBoxItem Value="5" Text="U - UPS International" />
										<telerik:RadComboBoxItem Value="6" Text="C - Customer Pick-Up" />
										<telerik:RadComboBoxItem Value="7" Text="S - Self" />
										<telerik:RadComboBoxItem Value="8" Text="A - Next Day Air" />
										<telerik:RadComboBoxItem Value="9" Text="AE - Next Day Air Early" />															                                     </Items>                                  
                                </telerik:RadComboBox>
                            </td>--%>
                             <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="CmbShipmentType" runat="server" TabIndex="61" AutoPostBack="true">                            
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPaymentCategory" runat="server" Text="Payment Category" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbPaymentCategory" runat="server" TabIndex="62">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>

                            <td><%--added by VivEk--%>
                                <asp:Label ID="lblRating" runat="server" Text="Rating"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadRating RenderMode="Lightweight" ID="RadRating" runat="server" Skin="WebBlue" OnRate="RadRating_Rate"
                                    AutoPostBack="true" TabIndex="63"></telerik:RadRating>
                            </td>
                            <td>
                                <asp:Button ID="clearRating" runat="server" Text="Remove Rating" ToolTip=" For Clear Rating "
                                    OnClick="btnclearRating_Click" TabIndex="64" CssClass="btn_TurGreen" />
                            </td>

                            <td>
                                <asp:Label ID="lblcmbDeliveryZone" runat="server" Text="Delivery Zone"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDeliveryZone" runat="server" SkinID="Pages_Combo" Filter="Contains"
                                    TabIndex="65">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCategory" runat="server" Text="Category" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCategory" runat="server" TabIndex="66">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:HiddenField ID="HiddenPassword" runat="server" Value="Labguru" />
                            </td>
                        </tr>



                    </table>
                    <%--********************************--%>
                </asp:Panel>
            </div>
        </div>
        <%--start rupesh--%>

        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label7" runat="server" Text="Excel Import (Download Excel Format and Attach to Deactivate Customers in Bulk)" SkinID="SectionHeaderLabel"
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
                        <td colspan="2">
                            <asp:HyperLink ID="lnkbtnDownloadFileFormat" runat="server" SkinID="NoSkin" Font-Bold="true"
                                Text="Download File Format" NavigateUrl="~/Import File/DeactivateCustomer.xlsx">
                            </asp:HyperLink>
                        </td>
                        <td colspan="2">
                            <asp:FileUpload ID="fuBtnUpload" runat="server" />
                        </td>
                        <td>
                            <asp:Button ID="btnAttached" runat="server" Text="Attach" CssClass="btn_TurGreen" OnClick="btnAttached_Click" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>

        <%--End rupesh--%>

        <%-- -----------------tabs set ends here-----------%>
        <%-----------------------------------------------link button-------------------------------------------------%>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Customer Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlLinkButton" runat="server">
                    <table class="PanelTable" border="0">
                        <%--<tr>
                        <td>
                            <asp:LinkButton ID="lnkbtnBlockingCustomerAccount" runat="server" Text="Blocking customer account"
                                CssClass="Operation_Button" TabIndex="28" Enabled="false" />
                        </td>
                        
                    </tr>--%>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnCompanyLevel" runat="server" Text="Availability Rule" CssClass="Operation_Button"
                                    TabIndex="67" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnCompanyPortalInfo" runat="server" Text="Portal Information"
                                    CssClass="Operation_Button" TabIndex="68" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnBranchInformation" runat="server" Text="Office Information"
                                    CssClass="Operation_Button" TabIndex="69" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnSetPreferences" runat="server" Text="Set Preferences" CssClass="Operation_Button"
                                    TabIndex="70" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnUploadDocuments" runat="server" Text="Upload Documents" CssClass="Operation_Button"
                                    TabIndex="71" />
                            </td>
                            <td colspan="3">

                                <asp:LinkButton ID="lnkbtnOpeningBalanceDocument" runat="server" Text="Opening Balance Document"
                                    CssClass="Operation_Button" TabIndex="72" />
                            </td>
                            <td colspan="3">
                                <asp:LinkButton ID="lnkbtnCustomerConfig" runat="server" Text="Customer Configuration" CssClass="Operation_Button"
                                    TabIndex="73" />
                            </td>

                             <td colspan="2">
                                

                                 <asp:LinkButton ID="lnkbtnProductMapping" runat="server" Text="Customer Product Mapping" CssClass="Operation_Button"
                                    TabIndex="74" />
                            </td>
                            <td colspan="3">
                                
                                <asp:Button ID="lnkbtnCustomerTransfer" runat="server" Text="Customer Transfer To Other Company" 
                                       CssClass="Operation_Button" Visible="true" Enabled="false" Style="text-decoration: underline;"
                                     />
                                    
                            </td>
                             <td>
                                <asp:LinkButton ID="lnkbtnCustomerDiscount" runat="server" Text="Customer Discount" CssClass="Operation_Button"
                                    TabIndex="75" Visible="true" />
                            </td>
                             
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnAccountingInfo" runat="server" Text="Accounting Information"
                                    CssClass="Operation_Button" TabIndex="74" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnCommunicationLevel" runat="server" Text="Communication Rule" CssClass="Operation_Button"
                                    TabIndex="75" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnAddAdditionalInformation" runat="server" Text="Add Additional Remark"
                                    CssClass="Operation_Button" TabIndex="76" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnMapTaxInfo" runat="server" Text="Map Tax Info"
                                    CssClass="Operation_Button" TabIndex="77" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnAWMapping" runat="server" Text="Allow Alloy Weight"
                                    CssClass="Operation_Button" TabIndex="78"/>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnBDE_DeliveryBoy_Mapping" runat="server" Text="Sales Person & Delivery Boy Mapping"
                                    CssClass="Operation_Button" TabIndex="79" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkFacebowFagCustomer" runat="server" Text=" Add Face bow Fag Customer"
                                    CssClass="Operation_Button" TabIndex="80"/>
                            </td>

                            <td>
                                <asp:LinkButton ID="lnkbtnCustomerPricelistMapping" runat="server" Text="Customized PriceList"
                                    CssClass="Operation_Button" Visible="true" Enabled="false" TabIndex="81" />

                            </td>

                            <td>
                                <u>
                                    <asp:Button ID="lnkPrintPriceList" runat="server" Text="Print Price List"
                                        CssClass="Operation_Button" Style="text-decoration: underline;" Visible="true" OnClick="btnPrintPOD_Click" Enabled="false" TabIndex="82" />
                                </u>
                            </td>
                           
                            <td>
                                <u>
                                    <asp:Button ID="btnPasswordVerification" runat="server" Text="Credit Card And eChecks"
                                        OnClick="btnPasswordVerification_Click" Style="text-decoration: underline;" CssClass="Operation_Button" Visible="true" Enabled="false" TabIndex="83"  />
                                </u>
                            </td>
                            <td>

                            </td>

                            <td>
                                 <asp:LinkButton ID="lnkbtnDefaultProductMapping" runat="server" Text="Customer Default Product Mapping" CssClass="Operation_Button" />
                            </td>

                            <td>
                                <asp:LinkButton ID="lnkbtnUpdateShipmentRate" runat="server" Text="Update Shipment Rate"
                                    CssClass="Operation_Button" TabIndex="84" Visible="false" />
                            </td>
                            <td>


                                <asp:LinkButton ID="lnkbtnCustomerCreditConfig" runat="server" Text="Credit Configuration"
                                    CssClass="Operation_Button" Visible="false" TabIndex="85"  />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnSalesmanmapping" runat="server" Text="Salesman Mapping"
                                    CssClass="Operation_Button" Visible="false" TabIndex="86"  />
                            </td>
                            <td></td>
                            <td>
                                <asp:LinkButton ID="lnkbtnParentBranchMapping" runat="server" Text="Parent Branch Information"
                                    CssClass="Operation_Button" Visible="false" Enabled="false" TabIndex="87"  />

                            </td>
                             <%-- <td style="display:none">
                                <u>
                                    <asp:Button ID="lnkbtnCreditCardAndeChecks" runat="server" Text="Credit Card And eChecks"
                                        CssClass="Operation_Button" Style="text-decoration: underline;" Visible="false"  Enabled="false" />
                                </u>
                            </td>--%>
                            


                        </tr>

                    </table>

                </asp:Panel>
            </div>
        </div>
        <%----------------------------------------------navigation---------------------------------------------%>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="88"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="89">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="90"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="91"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="92" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="93" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="94" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="95" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="96" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="97" />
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
                        <asp:Label ID="lblBooksIDCap" runat="server" Text="Books ID : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblBooksID" runat="server"></asp:Label>
                        &nbsp; &nbsp;
                        <asp:Button ID="btnResync" runat="server" Text="Re-sync" CssClass="btn_TurGreen" OnClick="btnResync_Click"  />
                    </td>
                    <td align="right">
                        <asp:Label ID="lblDeskIDCap" runat="server" Text="Desk ID : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblDeskID" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
            runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
            TargetControlID="lblScreenInformation" ContentScrolling="Auto">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblUserInformation" runat="server" Text="Customer Information"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>



        <telerik:RadToolTip ID="tltpPasswordVerification" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="440px" Height="140px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label5" runat="server" Text="Password Verification For Credit Card And e-Checks" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 20%"></asp:Label>
            <table>
                <tr>
                    <td></td>
                    <td></td>
                </tr>

            </table>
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
                    <td colspan="2">
                        <asp:Label ID="Label6" runat="server" Text="Password"></asp:Label>
                    </td>

                    <td colspan="2">
                        <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Withoutwidth"
                            ID="txt_Password" TabIndex="98" runat="server" Width="157px" TextMode="Password">
                        </telerik:RadTextBox>
                    </td>
                    <td></td>
                </tr>
                <tr>

                    <td colspan="2"></td>
                    <td>
                        <asp:Button ID="btn_SubmitPassword" runat="server" Text="Submit"
                            OnClick="btnSubmitPassword_Click" TabIndex="99" CssClass="btn_TurGreen" />
                    </td>

                </tr>
                </tr>
            </table>
        </telerik:RadToolTip>
        <%-- --------------------------------------------tool tip ends-----------------------------------------------------------------------------------%>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">

            <asp:RequiredFieldValidator ID="rqfvNatureOfBusiness" runat="server" ControlToValidate="cmbNatureOfBusiness"
                Display="None" ErrorMessage="Please Select Nature of Business" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCustomerCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerName" runat="server" ControlToValidate="txtCustomerName"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerAreaCode" runat="server" ControlToValidate="txtCustomerAreacode"
                ValidationGroup="SavingValidation" Display="None" ErrorMessage="*" SetFocusOnError="True"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvLanguage" runat="server" ControlToValidate="cmbLanguage"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvUploadScanDocBasedOn" runat="server" ControlToValidate="cmbUploadScanDocBasedOn"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvTeethNumberingSystem" runat="server" ControlToValidate="txtTeethNumberingSystemCode"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvQCCode" runat="server" ControlToValidate="txtQCCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCompany" runat="server" ControlToValidate="txtCompanycode"
                Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCompanyName" runat="server" ControlToValidate="txtCustomerName"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvOverruleReason" runat="server" ControlToValidate="txtOverruleReason"
                Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="revEmailAddress" runat="server" ErrorMessage="*"
                ValidationGroup="SavingValidation" Display="Dynamic" ControlToValidate="txtPreferedEmailID"
                SetFocusOnError="True" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
            <asp:RequiredFieldValidator ID="rqfvRatePerShipment" runat="server" ControlToValidate="txtRatePerShipment"
                Enabled="false" Display="None" ErrorMessage="Please Provide Rate Per Shipment"
                SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvShipmentRate" runat="server" ControlToValidate="cmbShipmentRate"
                Enabled="false" Display="None" ErrorMessage="Please Select Shipment Rate" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvConvenienceFee" runat="server" ControlToValidate="txtConvenienceFee"
                Enabled="false" Display="None" ErrorMessage="Please Provide Convenience Fee"
                SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvConvenienceFeeCriteria" runat="server" ControlToValidate="txtConvenienceFeeCriteria"
                Enabled="false" Display="None" ErrorMessage="Please Provide Convenience Fee Criteria"
                SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerAccountGroupCode" runat="server" ControlToValidate="txtCustomerAccountGroupCode"
                Display="None" ErrorMessage="Please Provide Cust. a/c group" SetFocusOnError="True" ValidationGroup="SavingValidation" Visible="false">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSource" runat="server" ControlToValidate="cmbSource"
                Display="None" ErrorMessage="Please Select Source" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCmbPaymentCategory" runat="server" ControlToValidate="cmbPaymentCategory"
                Display="None" ErrorMessage="Please Select Payment Category." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCmbCategory" runat="server" ControlToValidate="cmbCategory"
                Display="None" ErrorMessage="Please Select Category." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

            <%--<asp:RequiredFieldValidator ID="rqfvtxtMobileNo" runat="server" ControlToValidate="txtMobileNo"
                Display="None" ErrorMessage="Please Select Mobile No." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvtxtEmailID" runat="server" ControlToValidate="txtEmailID"
                Display="None" ErrorMessage="Please Select Email ID." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <%--   <asp:RequiredFieldValidator ID="rqfcmbCustomerUserRole" runat="server" ControlToValidate="cmbCustomerUserRole"
                Display="None" ErrorMessage="Please Select 	Customer User Role." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>




            <%--<asp:RequiredFieldValidator ID="rqfvcmbAccount" runat="server" ControlToValidate="cmbAccount"
                Display="None" ErrorMessage="Please Select Account Group" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
