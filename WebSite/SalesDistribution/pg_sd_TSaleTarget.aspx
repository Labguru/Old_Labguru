<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_sd_TSaleTarget.aspx.cs"
    Inherits="DentaSoft.SalesDistribution.pg_sd_TSaleTarget" Theme="MetaCubeSkin"
    StylesheetTheme="SalesDistributionSkin" %>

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
            
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmTSaleTarget" runat="server" defaultbutton="btnrdwinclose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        EnablePageHeadUpdate="false" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                        LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblDocumentno" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtYearcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtYearcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtYear" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfYearID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPeriod" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPeriodcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPeriodID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPeriodcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPeriodcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPeriod" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPeriodID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDocumentno">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbntnDocumentno">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbStatus">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomercodefrom">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomercodefrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerfrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerfromID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerfrom">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerfrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomercodefrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerfrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerfromID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomercodeto">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomercodeto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomertoID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerto">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomercodeto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomertoID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomergroupcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomergroupcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomergroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomergroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomergroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomergroupcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomergroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomercategorycode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomercategorycode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomercategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomercategory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCustomercategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomercategorycode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomercategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemcodefrom">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtItemcodefrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemfrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemFromID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemcodefrom">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnItemcodefrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemcodefrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemfrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemFromID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemcodeto">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtItemcodeto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCodeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemto">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnItemto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemcodeto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCodeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemgroupcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtItemgroupcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemgroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemgroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnItemgroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemgroupcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemgroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemcategorycode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtItemcategorycode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemcategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemcategory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnItemcategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemcategorycode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemcategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalespersoncodefrom">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSalespersoncodefrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalespersonfrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesPersonFromID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalespersonfrom">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSalespersonfrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalespersoncodefrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalespersonfrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesPersonFromID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalespersoncodeto">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSalespersoncodeto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalespersonto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesPersonToID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalespersonto">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSalespersonto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalespersoncodeto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalespersonto" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesPersonToID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalesorganizationcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtSalesorganizationcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesorganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSalesorganization">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="imgbtnSalesorganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesorganizationcode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSalesorganization" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSalesOrganizationID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdSaleTargetDetailInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdSaleTargetDetailInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSaleTargetInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="SALES TARGET" SkinID="ScreenInformation"
                    class="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/SalesDistribution_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="-1"></asp:LinkButton>
                    <telerik:RadTextBox ID="txtRecord_Top" runat="server" SkinID="SalesDistribution_Tiny_TextBox_For_RecordCount"
                        TabIndex="-1" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true">
                    </telerik:RadTextBox>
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
                    <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" ValidationGroup="SavingValidation" OnClick="btnPrint_Click" CommandName="Print"
                        TabIndex="-1" />
                    <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                        Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="-1" />
                    <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="-1" />
                    <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="-1" />
                    <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="-1" />
                    <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="-1" />
                    <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" ValidationGroup="SavingValidation" CommandName="SaveAndAuthorize"
                        OnClick="btnSaveAndAuthorize_Click" TabIndex="-1" />
                    <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                        TabIndex="-1" Width="60px" CommandName="Language" OnClick="btnLanguage_Click" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlSaleTargetInformation" runat="server">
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
                            <asp:Label ID="lblNumberingType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="SalesDistribution_Combo"
                                HighlightTemplatedItems="true" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged"
                                TabIndex="1">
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
                            <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                            <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNumberingDescription" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblYear" runat="server" Text="Year" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtYearcode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtYearcode_TextChanged"
                                TabIndex="2">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnYear" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnYear_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtYear" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfYearID" runat="server" />
                            <asp:HiddenField ID="hdfParentBudgetAccountDefiantionID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblPeriod" runat="server" Text="Period" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPeriodcode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtPeriodcode_TextChanged"
                                TabIndex="3">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPeriod" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnPeriod_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPeriod" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfPeriodID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDocumentno" runat="server" Text="Document no." SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDocumentno" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbntnDocumentno" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbntnDocumentno_Click" />
                            <asp:HiddenField ID="hdfDocumentID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblDocumentdate" runat="server" Text="Document date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpDocumentdate" runat="server"
                                TabIndex="5">
                            </telerik:RadDatePicker>
                        </td>--%>
                       <%-- <td class="calendar">
                            <asp:TextBox ID="dtpDocumentdate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="5" />
                            <asp:Calendar ID="calDocumentdate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calDocumentdate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceDocumentdate" runat="server" TargetControlID="dtpDocumentdate"
                                PopupControlID="calDocumentdate" BehaviorID="Documentdate" />
                        </td>--%>
                        <td> 
                    <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpDocumentdate" runat="server"
                                    TabIndex="5" Enabled="true">
                                </telerik:RadDatePicker>
                            </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="SalesDistribution_Combo"
                                TabIndex="6">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReferenceentryno" runat="server" Text="Ref. entry no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReferenceentryno" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" TabIndex="7">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEntrydate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td>
                            <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpEntrydate" runat="server"
                                TabIndex="8">
                            </telerik:RadDatePicker>
                        </td>--%>
                       <%-- <td class="calendar">
                            <asp:TextBox ID="dtpEntrydate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="SalesDistribution_TextBox_For_Date"
                                TabIndex="8" />
                            <asp:Calendar ID="calEntrydate" runat="server" TabIndex="-1" SkinID="SalesDistribution_Calendar"
                                OnSelectionChanged="calEntrydate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEntrydate" runat="server" TargetControlID="dtpEntrydate"
                                PopupControlID="calEntrydate" BehaviorID="Entrydate" />
                        </td>--%>
                        <td> 
                    <telerik:RadDatePicker SkinID="SalesDistribution_DTP" ID="dtpEntrydate" runat="server"
                                    TabIndex="8" Enabled="true">
                                </telerik:RadDatePicker>
                            </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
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
            <asp:Panel ID="pnlSearchCriteria" runat="server">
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
                            <asp:CheckBox ID="ChkGeneratecustomercombination" runat="server" Text="Generate customer combination"
                                SkinID="CheckBox_NotAvalilableSearchFieldIndicator" TabIndex="9" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerfrom" runat="server" Text="Customer from"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomercodefrom" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomercodefrom_TextChanged"
                                TabIndex="10">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerfrom" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCustomerfrom_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerfrom" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerFromID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblCustomercodeto" runat="server" Text="Customer to"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomercodeto" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomercodeto_TextChanged"
                                TabIndex="11">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerto" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCustomerto_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerto" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerToID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomergroup" runat="server" Text="Customer group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomergroupcode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomergroupcode_TextChanged"
                                TabIndex="12">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomergroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCustomergroup_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomergroup" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerGroupID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblCustomercategory" runat="server" Text="Customer category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomercategorycode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomercategorycode_TextChanged"
                                TabIndex="13">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomercategory" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnCustomercategory_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomercategory" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCustomerCategoryID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:CheckBox ID="ChkGenerateitemcombination" runat="server" Text="Generate item combination"
                                SkinID="CheckBox_NotAvalilableSearchFieldIndicator" TabIndex="14" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemcodefrom" runat="server" Text="Item from"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtItemcodefrom" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemcodefrom_TextChanged"
                                TabIndex="15">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnItemcodefrom" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnItemcodefrom_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemfrom" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfItemFromID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblItemcodeto" runat="server" Text="Item to"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtItemcodeto" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemcodeto_TextChanged"
                                TabIndex="16">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnItemto" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnItemto_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemto" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfItemToID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemgroupcode" runat="server" Text="Item group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtItemgroupcode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemgroupcode_TextChanged"
                                TabIndex="17">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnItemgroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnItemgroup_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemgroup" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfItemGroupID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblItemcategorycode" runat="server" Text="Item category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtItemcategorycode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemcategorycode_TextChanged"
                                TabIndex="18">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnItemcategory" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnItemcategory_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemcategory" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfItemCategoryID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:CheckBox ID="ChkSalespersoncombination" runat="server" Text="Generate sales person combination"
                                SkinID="CheckBox_NotAvalilableSearchFieldIndicator" TabIndex="19" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSalespersoncodefrom" runat="server" Text="Sales person from"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalespersoncodefrom" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtSalespersoncodefrom_TextChanged"
                                TabIndex="20">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalespersonfrom" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnSalespersonfrom_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalespersonfrom" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSalesPersonFromID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblSalespresoncodeto" runat="server" Text="Sales person to"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalespersoncodeto" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtSalespersoncodeto_TextChanged"
                                TabIndex="21">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalespersonto" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnSalespersonto_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalespersonto" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSalesPersonToID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:CheckBox ID="ChkSalesorganizationcombination" runat="server" Text="Generate sales organization combination"
                                SkinID="CheckBox_NotAvalilableSearchFieldIndicator" TabIndex="22" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSalesorganizationcode" runat="server" Text="Sales organization"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalesorganizationcode" runat="server" SkinID="SalesDistribution_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtSalesorganizationcode_TextChanged"
                                TabIndex="23">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalesorganization" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnSalesorganization_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalesorganization" runat="server" SkinID="SalesDistribution_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSalesOrganizationID" runat="server" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td colspan="2" style="padding-right: 3%;" align="right">
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get Details" CssClass="Button"
                                OnClick="btnGetDetail_Click" CommandName="GetDetail" TabIndex="24" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <table class="PanelTable">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdSaleTargetDetailInformation" runat="server" SkinID="SalesDistribution_Grid_Without_Height_Paging"
                            AllowPaging="true" AllowCustomPaging="true" ClientSettings-Scrolling-EnableVirtualScrollPaging="true"
                            PageSize="10" Height="280px" OnPreRender="grdSaleTargetDetailInformation_PreRender"
                            OnPageIndexChanged="grdSaleTargetDetailInformation_PageIndexChanged" OnNeedDataSource="grdSaleTargetDetailInformation_NeedDataSource"
                            OnItemCreated="grdSaleTargetDetailInformation_ItemCreated" OnItemDataBound="grdSaleTargetDetailInformation_ItemDataBound"
                            OnItemCommand="grdSaleTargetDetailInformation_ItemCommand">
                            <MasterTableView CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <table id="tblCommandItem" runat="server">
                                        <tr>
                                            <td>
                                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                    onkeydown="AddNewRow(grdSaleTargetDetailInformation)" TabIndex="25">
                                                </asp:LinkButton>
                                            </td>
                                            <td>
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="lblFixedColumnText" Text="Selected Customer : " runat="server" Font-Bold="true"
                                                    SkinID="NoSkin"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </CommandItemTemplate>
                                <%--<CommandItemTemplate>
                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                        AccessKey="A" OnKeyDown="AddNewRow(grdSaleTargetDetailInformation)" TabIndex="25">
                                    </asp:LinkButton>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Customer : " runat="server" SkinID="No_Skin"></asp:Label>
                                    <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                </CommandItemTemplate>--%>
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
                                    <telerik:GridNumericColumn DataField="SalesTargetDetailID" UniqueName="SalesTargetDetailID"
                                        Visible="false" ReadOnly="true" NumericType="Number" />
                                    <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="SalesTargetID" UniqueName="SalesTargetID" Visible="false"
                                        ReadOnly="true" NumericType="Number" />
                                    <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                        NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode" HeaderText="Customer Code"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                        HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="SalesOrganizationID" UniqueName="SalesOrganizationID"
                                        Visible="false" NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="SalesOrganizationCode" UniqueName="SalesOrganizationCode@"
                                        HeaderText="Sales Organization Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="SalesOrganization" UniqueName="SalesOrganization"
                                        HeaderText="Sales Organization" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridNumericColumn DataField="SalesPersonEmployeeID" UniqueName="SalesPersonEmployeeID"
                                        Visible="false" NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="SalesPersonEmployeeCode" UniqueName="SalesPersonEmployeeCode@"
                                        HeaderText="Sales Person Employee Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="SalesPersonEmployee" UniqueName="SalesPersonEmployee"
                                        HeaderText="Sales Person Employee" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                        NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="[ Item Code ]"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item" HeaderStyle-Width="250px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridNumericColumn DataField="UOMID" UniqueName="UOMID" Visible="false" NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="UOMCode" UniqueName="UOMCode@" HeaderText="UOM Code"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" HeaderStyle-Font-Bold="false" />
                                    <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM" HeaderText="UOM" HeaderStyle-Width="250px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridCheckBoxColumn DataField="DecimalAllowed" UniqueName="DecimalAllowed"
                                        HeaderText="Decimal Allowed" DataType="System.Boolean" HeaderStyle-Width="70px"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                                    </telerik:GridCheckBoxColumn>
                                    <%--<telerik:GridNumericColumn DataField="AmendmentNo" UniqueName="AmendmentNo" HeaderText="Revision No."
                                        ItemStyle-HorizontalAlign="Right" DataType="System.Decimal" HeaderStyle-Width="150px" />--%>
                                    <telerik:GridBoundColumn DataField="AmendmentNo" UniqueName="AmendmentNo" HeaderText="Revision No."
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="150px" />
                                    <telerik:GridCheckBoxColumn DataField="IsLastAmendment" HeaderText="IsLastAmendment"
                                        DataType="System.Boolean" ItemStyle-Width="75px" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="AmmendTrue" HeaderText="AmmendTrue" DataType="System.Boolean"
                                        ItemStyle-Width="75px" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                        Visible="false" />
                                    <%--<telerik:GridNumericColumn DataField="TargetQuantity" UniqueName="TargetQuantity"
                                        HeaderText="Target Quantity" ItemStyle-HorizontalAlign="Right" DataType="System.Decimal"
                                        HeaderStyle-Width="150px" />--%>
                                    <telerik:GridBoundColumn DataField="TargetQuantity" UniqueName="TargetQuantity" HeaderText="Target Quantity"
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="150px" />
                                    <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID#" HeaderText="Currency"
                                        HeaderStyle-Width="200px" DataType="System.Byte" DataSourceID="dsCurrencyID"
                                        ListTextField="ISOCode" ListValueField="CurrencyID">
                                    </telerik:GridDropDownColumn>
                                    <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                        HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" Visible="false">
                                    </telerik:GridBoundColumn>
                                    <%--<telerik:GridNumericColumn DataField="TargetRevenue" UniqueName="TargetRevenue" HeaderText="Target Revenue"
                                        ItemStyle-HorizontalAlign="Right" DataType="System.Decimal" HeaderStyle-Width="150px" />--%>
                                    <telerik:GridBoundColumn DataField="TargetRevenue" UniqueName="TargetRevenue" HeaderText="Target Revenue"
                                        DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                        HeaderStyle-Width="150px" />
                                    <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                        HeaderStyle-Width="500px" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Lang.)"
                                        HeaderStyle-Width="500px" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                         ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                         ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <%---------------------------navigation buttons---------------------------------%>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="34"></asp:LinkButton>
                    <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="SalesDistribution_Tiny_TextBox_For_RecordCount"
                        TabIndex="35" OnTextChanged="txtRecord_TextChanged" AutoPostBack="true">
                    </telerik:RadTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="36"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" TabIndex="37"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" ValidationGroup="SavingValidation" OnClick="btnPrint_Click" CommandName="Print"
                        TabIndex="27" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="28" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="29" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="30" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="31" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="32" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" SkinID="SalesDistribution_Operation_Button" CommandName="SaveAndAuthorize"
                        ValidationGroup="SavingValidation" OnClick="btnSaveAndAuthorize_Click" TabIndex="26" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="33" OnClick="btnLanguage_Click" />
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
        </table>
    </telerik:RadToolTip>
    <%------------------tooltip end here----------------------------%>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:SqlDataSource ID="dsCurrencyID" runat="server" OnInit="dsCurrencyID_Init"></asp:SqlDataSource>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvYear" runat="server" ControlToValidate="txtYearcode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvPeriod" runat="server" ControlToValidate="txtPeriodcode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvDocumentno" runat="server" ControlToValidate="txtDocumentno"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvDocumentdate" runat="server" ControlToValidate="dtpDocumentdate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEntrydate" runat="server" ControlToValidate="dtpEntrydate"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    </form>
</body>
</html>
