<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_mm_Stock.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_mm_Stock" Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
    <form id="frmMMStock" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
        OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
        EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <ClientEvents OnRequestStart="centerLoadingPanel" OnResponseEnd="OnResponseEnd">
        </ClientEvents>
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReport">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformationWithoutCheckBox" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlUOM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdjustmentType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdjustmentCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationunitScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_CMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_OU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_WH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlStockValueOptionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlmovementtype" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlsuppliercustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlGroupby" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCombomovementtype" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlforstockitem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConsiderActualStock" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeSubGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeItemsInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReportType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformationWithoutCheckBox" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlUOM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdjustmentType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdjustmentCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationunitScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_CMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_OU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_WH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlmovementtype" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlsuppliercustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlGroupby" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCombomovementtype" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlforstockitem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConsiderActualStock" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeSubGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeItemsInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformationWithoutCheckBox" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlUOM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdjustmentType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdjustmentCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationunitScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_CMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_OU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_WH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlmovementtype" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlsuppliercustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlGroupby" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCombomovementtype" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlforstockitem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConsiderActualStock" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeSubGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeItemsInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlBr1" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr2" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBr3" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformationWithoutCheckBox" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlUOM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouse" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdjustmentType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdjustmentCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationunitScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_CMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_OU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_WH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlmovementtype" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlsuppliercustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlGroupby" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="PnlCombomovementtype" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlforstockitem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlConsiderActualStock" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeSubGroupInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlIncludeItemsInformation" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCodeWithGrid">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCodeWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyIDWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompanyWithGrid">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCodeWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyIDWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPhysicalInventoryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPhysicalInventoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPhysicalInventoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPhysicalInventoryPlan">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPhysicalInventoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPhysicalInventoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfReferenceID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCodeWithoutChk">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCodeWithoutChk" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCompanyWithoutChk" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyWithoutChk" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyIDWithoutChk" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompanyWithoutChk">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCodeWithoutChk" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCompanyWithoutChk" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyWithoutChk" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyIDWithoutChk" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeScopeLevel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationunitScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetailScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeItemWiseSL">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rqfvItemSL" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblItemScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformationScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetailItemScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbScopeLevel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyInformationWithoutCheckBox" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlUOM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCompanyScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOrganizationunitScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlmovementtype" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlWarehouseScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_CMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_OU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevel_WH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlGroupby" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeCompany">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCodeWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyIDWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCompanyWithGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetailCompany" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCompany" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtUOMCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtUOMCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfUOMID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtUOM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnUOM">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtUOMCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfUOMID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtUOM" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemTypeCodeScopeLevelWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemTypeIDScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeCodeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemTypeScopeLevelWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemTypeIDScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeCodeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemGroupCodeScopeLevelWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupIDScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCodeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemGroupScopeLevelWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupIDScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCodeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCategoryCodeScopeLevelWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryIDScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCodeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemCategoryScopeLevelWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryIDScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCodeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCodeScopeLevel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyIDScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCodeScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompanyScopeLevel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyIDScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCodeScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCodeScopeLevelCMPY">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyIDScopeLevelCMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCodeScopeLevelCMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyScopeLevelCMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompanyScopeLevelCMPY">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCompanyIDScopeLevelCMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyCodeScopeLevelCMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCompanyScopeLevelCMPY" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCodeScopeLevel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitIDScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCodeScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitScopeLevel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitIDScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCodeScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCodeScopeLevelOU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitIDScopeLevelOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCodeScopeLevelOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitScopeLevelOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitScopeLevelOU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitIDScopeLevelOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCodeScopeLevelOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitScopeLevelOU" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWarehouseCodeScopeLevel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfWarehouseIDScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseCodeScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWarehouseScopeLevel">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfWarehouseIDScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseCodeScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseScopeLevel" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWarehouseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfWarehouseID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouse" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWarehouse">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfWarehouseID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouse" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkAllWarehouses">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="chkAllWarehouses" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWarehouseID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouse" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnWarehouse" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWarehouseCodeScopeLevelWH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfWarehouseIDScopeLevelWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseCodeScopeLevelWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseScopeLevelWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWarehouseScopeLevelWH">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfWarehouseIDScopeLevelWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseCodeScopeLevelWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseScopeLevelWH" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCodeScopeLevelWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemScopeLevelWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemIDScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCodeScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemCategoryCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemCategory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemTypeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtItemGroupCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnItemGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailScopeLevelWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlScopeLevelWiseInformationGrid" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailItemScopeLevelWise">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformationScopeLevelWise" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailCompany">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCompany" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbmovement">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlmovementtype" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optCustomRange">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optCWDuration">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="optCWCustomRange">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCompareWith" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="ChkGrpCmpStk">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlforstockitem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="STOCK REPORT" CssClass="Screen_HeaderInformation"
                    SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder">
        <br />
        <asp:Panel ID="pnlReport" runat="server">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblReport" runat="server" Text="Report" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbReport" runat="server" SkinID="Logistic_Combo_Max" TabIndex="1"
                            OnSelectedIndexChanged="cmbReport_SelectedIndexChanged" AutoPostBack="true">
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlReportType" runat="server">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblReportType" runat="server" Text="Report type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbReportType" runat="server" SkinID="Logistic_Combo_Max"
                            TabIndex="2" OnSelectedIndexChanged="cmbReportType_SelectedIndexChanged" AutoPostBack="true">
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlScopeLevel" runat="server">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblCmbScopeLevel" runat="server" Text="Scope Level" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbScopeLevel" runat="server" SkinID="Logistic_Combo_Max"
                            TabIndex="2" OnSelectedIndexChanged="cmbScopeLevel_SelectedIndexChanged" AutoPostBack="true">
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <%--<asp:Panel ID="pnlAdjustmentCategory" runat="server">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                </tr>
            </table>
        </asp:Panel>--%>
        <asp:Panel ID="PnlCombomovementtype" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblmovementtype" runat="server" Text="Movement type"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbmovement" runat="server" AutoPostBack="true" SkinID="Logistic_Combo_Max"
                            OnSelectedIndexChanged="cmbmovement_SelectedIndexChanged" TabIndex="3">
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlCompanyInformationWithoutCheckBox" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblCompanyWithoutChk" runat="server" Text="Company" ></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtCompanyCodeWithoutChk" TabIndex="3" Enabled ="false"
                            AutoPostBack="true" OnTextChanged="txtCompanyCodeWithoutChk_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnCompanyWithoutChk" Enabled="false" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnCompanyWithoutChk_click" />
                        <asp:HiddenField ID="hdfCompanyIDWithoutChk" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtCompanyWithoutChk" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlUOM" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblUOM" runat="server" Text="UOM"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtUOMCode" TabIndex="3" AutoPostBack="true"
                            OnTextChanged="txtUOMCode_TextChanged" AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnUOM" runat="server" OnClick="imgbtnUOM_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfUOMID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtUOM" runat="server" SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlWarehouse" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblWarehouse" runat="server" Text="Warehouse" Visible="false"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtWarehouseCode" TabIndex="3" Visible="false"
                            AutoPostBack="true" OnTextChanged="txtWarehouseCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnWarehouse" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnWarehouse_click" Visible="false" />
                        <asp:HiddenField ID="hdfWarehouseID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtWarehouse" runat="server" SkinID="Logistic_Text_ReadOnly" Visible="false"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td colspan="2">
                        <asp:CheckBox ID="chkAllWarehouses" runat="server" Text="All warehouses" TabIndex="4" Visible="false"
                            AutoPostBack="true" OnCheckedChanged="chkAllWarehouses_CheckedChanged" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlScopeLevelWiseInformation" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblItemTypeScopeLevelWise" runat="server" Text="Item type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemTypeCodeScopeLevelWise"
                            TabIndex="4" AutoPostBack="true" OnTextChanged="txtItemTypeCodeScopeLevelWise_TextChanged"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemTypeScopeLevelWise" runat="server" OnClick="imgbtnItemTypeScopeLevelWise_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemTypeIDScopeLevelWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemTypeScopeLevelWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblItemGroupScopeLevelWise" runat="server" Text="Item group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemGroupCodeScopeLevelWise"
                            TabIndex="4" AutoPostBack="true" OnTextChanged="txtItemGroupCodeScopeLevelWise_TextChanged"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemGroupScopeLevelWise" runat="server"
                            OnClick="imgbtnItemGroupScopeLevelWise_Click" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemGroupIDScopeLevelWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemGroupScopeLevelWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblItemCategoryScopeLevelWise" runat="server" Text="Item category"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCategoryCodeScopeLevelWise"
                            TabIndex="5" AutoPostBack="true" OnTextChanged="txtItemCategoryCodeScopeLevelWise_TextChanged"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemCategoryScopeLevelWise" runat="server"
                            OnClick="imgbtnItemCategoryScopeLevelWise_Click" ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemCategoryIDScopeLevelWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemCategoryScopeLevelWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSelectionTypeScopeLevelWise" runat="server" Text="Selection type"
                            SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionTypeScopeLevel" runat="server" AutoPostBack="true"
                            SkinID="Logistic_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeScopeLevel_SelectedIndexChanged"
                            TabIndex="6">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblSelectionTypeItemWiseSL" runat="server" Text="Selection type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionTypeItemWiseSL" runat="server" AutoPostBack="true"
                            SkinID="Logistic_Combo_Max" OnSelectedIndexChanged=" cmbSelectionTypeItemWiseSL_SelectedIndexChanged"
                            TabIndex="7">
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Panel ID="pnlCompanyScopeLevel" runat="server" Visible="false" BorderStyle="None">
                            <table class="PanelTable_1" border="0">
                                <tr>
                                    <td class="TD1_1">
                                    </td>
                                    <td class="TD1_2">
                                    </td>
                                    <td class="TD1_3">
                                    </td>
                                    <td class="TD6">
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblCompanyScopeLevel" runat="server" Text="Company"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtCompanyCodeScopeLevel" TabIndex="8"
                                            AutoPostBack="true" OnTextChanged="txtCompanyCodeScopeLevel_TextChanged" AutoCompleteType="Disabled"
                                            runat="server">
                                        </telerik:RadTextBox>
                                        <asp:ImageButton TabIndex="-1" ID="imgbtnCompanyScopeLevel" runat="server" ImageUrl="../Image/Component_Search.png"
                                            OnClick="imgbtnCompanyScopeLevel_click" />
                                        <asp:HiddenField ID="hdfCompanyIDScopeLevel" runat="server" />
                                    </td>
                                    <td colspan="2">
                                        <telerik:RadTextBox ID="txtCompanyScopeLevel" runat="server" SkinID="Logistic_Text_ReadOnly"
                                            TabIndex="-1">
                                        </telerik:RadTextBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="pnlOrganizationUnitScopeLevel" runat="server" Visible="false">
                            <table class="PanelTable_1">
                                <tr>
                                    <td class="TD1_1">
                                    </td>
                                    <td class="TD1_2">
                                    </td>
                                    <td class="TD1_3">
                                    </td>
                                    <td class="TD6">
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblOrganizationUnitScopeLevel" runat="server" Text="Org. unit"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtOrganizationUnitCodeScopeLevel"
                                            TabIndex="8" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCodeScopeLevel_TextChanged"
                                            AutoCompleteType="Disabled" runat="server">
                                        </telerik:RadTextBox>
                                        <asp:ImageButton TabIndex="-1" ID="imgbtnOrganizationUnitScopeLevel" runat="server"
                                            ImageUrl="../Image/Component_Search.png" OnClick="imgbtnOrganizationUnitScopeLevel_click" />
                                        <asp:HiddenField ID="hdfOrganizationUnitIDScopeLevel" runat="server" />
                                    </td>
                                    <td colspan="2">
                                        <telerik:RadTextBox ID="txtOrganizationUnitScopeLevel" runat="server" SkinID="Logistic_Text_ReadOnly"
                                            TabIndex="-1">
                                        </telerik:RadTextBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="pnlWarehouseScopeLevel" runat="server" Visible="false">
                            <table class="PanelTable_1">
                                <tr>
                                    <td class="TD1_1">
                                    </td>
                                    <td class="TD1_2">
                                    </td>
                                    <td class="TD1_3">
                                    </td>
                                    <td class="TD6">
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblWarehouseScopeLevel" runat="server" Text="Warehouse" Visible="false"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtWarehouseCodeScopeLevel" TabIndex="8" Visible="false"
                                            AutoPostBack="true" OnTextChanged="txtWarehouseCodeScopeLevel_TextChanged" AutoCompleteType="Disabled"
                                            runat="server">
                                        </telerik:RadTextBox>
                                        <asp:ImageButton TabIndex="-1" ID="imgbtnWarehouseScopeLevel" runat="server" ImageUrl="../Image/Component_Search.png"
                                            OnClick="imgbtnWarehouseScopeLevel_click" Visible="false" />
                                        <asp:HiddenField ID="hdfWarehouseIDScopeLevel" runat="server" Visible="false" />
                                    </td>
                                    <td colspan="2">
                                        <telerik:RadTextBox ID="txtWarehouseScopeLevel" runat="server" SkinID="Logistic_Text_ReadOnly" Visible="false"
                                            TabIndex="-1">
                                        </telerik:RadTextBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                    <td>
                        <asp:Label ID="lblItemScopeLevelWise" runat="server" Text="Item"></asp:Label>
                    </td>
                    <td>
                       
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCodeScopeLevelWise" TabIndex="9"
                            AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtItemCodeScopeLevelWise_TextChanged"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemScopeLevelWise" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnItemScopeLevelWise_Click" />
                        <asp:HiddenField ID="hdfItemIDScopeLevelWise" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemScopeLevelWise" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlScopeLevelWiseInformationGrid" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    <td colspan="4">
                        <telerik:RadGrid ID="grdScopeLevelWise" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdScopeLevelWise_PreRender" AllowMultiRowEdit="true" Height="300px"
                            TabIndex="10">
                            <MasterTableView EditMode="InPlace">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdScopeLevelWise_ToggleRowSelection"
                                                AutoPostBack="True" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdScopeLevelWise_ToggleSelectedState"
                                                AutoPostBack="True" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                        Visible="false" NumericType="Number" ReadOnly="true" />
                                    <telerik:GridNumericColumn DataField="WarehouseID" UniqueName="WarehouseID" Visible="false"
                                        NumericType="Number" ReadOnly="true" />
                                    <telerik:GridNumericColumn DataField="CompanyID" UniqueName="CompanyID" Visible="false"
                                        NumericType="Number" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" DataType="System.String"
                                        HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                        DataType="System.String" HeaderStyle-Width="200px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderStyle-Width="200px" DataField="Description1" HeaderText="Description (Org. Lang.)"
                                        DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling SaveScrollPosition="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                    <td colspan="4">
                        <telerik:RadGrid ID="grdItemInformationScopeLevelWise" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdItemInformationScopeLevel_PreRender" AllowMultiRowEdit="true"
                            Height="300px" TabIndex="11" AllowCustomPaging="true" AllowPaging="true" PageSize="10"
                            OnPageIndexChanged="grdItemInformationScopeLevel_PageIndexChanged" OnNeedDataSource="grdItemInformationScopeLevel_NeedDataSource">
                            <MasterTableView EditMode="InPlace">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center" HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                        NumericType="Number" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Item Code"
                                        DataType="System.String" HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Item"
                                        DataType="System.String" HeaderStyle-Width="200px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderStyle-Width="200px" DataField="Description1" HeaderText="Item (Org. Lang.)"
                                        DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling EnableVirtualScrollPaging="true" SaveScrollPosition="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" align="right" style="padding-right: 3%">
                        <asp:Button ID="btnGetDetailScopeLevelWise" runat="server" Text="Get Detail" CssClass="Button"
                            ValidationGroup="GetValidation" OnClick="btnGetDetailScopeLevelWise_Click" CommandName="GetDetail"
                            TabIndex="12" />
                    </td>
                    <td colspan="4" align="right" style="padding-right: 3%">
                        <asp:Button ID="btnGetDetailItemScopeLevelWise" runat="server" Text="Get Detail"
                            CssClass="Button" ValidationGroup="GetValidation" OnClick="btnGetDetailItemScopeLevelWise_Click"
                            CommandName="GetDetail" TabIndex="13" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlsuppliercustomer" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                        <asp:Label ID="lblSupplier" runat="server" Text="Supplier"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox AutoCompleteType="Disabled" TabIndex="13" ID="txtSupplierCode"
                            runat="server" AutoPostBack="true" OnTextChanged="txtSupplierCode_TextChanged"
                            SkinID="Logistic_Text_Mid">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnSupppler" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnSupppler_click" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtSupplierDescription" runat="server"
                            SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfSupplierID" runat="server" />
                    </td>
                    <td>
                        <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Logistic_Text_Mid"
                            AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged"
                            TabIndex="19">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                            TabIndex="-1" OnClick="imgbtnCustomer_Click" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfCustomerID" runat="server" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlmovementtype" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    <td colspan="8">
                        <telerik:RadGrid ID="grdMovementtype" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdMovementtype_PreRender" AllowMultiRowEdit="true" Height="200px"
                            TabIndex="11">
                            <MasterTableView EditMode="InPlace">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdMovementtype_ToggleRowSelection"
                                                AutoPostBack="True" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdMovementtype_ToggleSelectedState"
                                                AutoPostBack="True" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn DataField="SoftwareSubComponentID" UniqueName="SoftwareSubComponentID"
                                        Visible="false" NumericType="Number" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Business process"
                                        DataType="System.String" HeaderStyle-Width="200px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderStyle-Width="200px" DataField="Buisnessprocess1" HeaderText="Business process(Org. Lang.)"
                                        DataType="System.String" ReadOnly="true" UniqueName="Buisnessprocess1" HeaderStyle-Font-Italic="true"
                                        Visible="false" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling SaveScrollPosition="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlScopeLevel_CMPY" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblCompanyScopeLevelCMPY" runat="server" Text="Company"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtCompanyCodeScopeLevelCMPY"
                            TabIndex="8" AutoPostBack="true" OnTextChanged="txtCompanyCodeScopeLevel_CMPY_TextChanged"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnCompanyScopeLevelCMPY" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnCompanyScopeLevel_CMPY_click" />
                        <asp:HiddenField ID="hdfCompanyIDScopeLevelCMPY" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtCompanyScopeLevelCMPY" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlScopeLevel_OU" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblOrganizationUnitScopeLevelOU" runat="server" Text="Org. unit"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtOrganizationUnitCodeScopeLevelOU"
                            TabIndex="8" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCodeScopeLevel_OU_TextChanged"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnOrganizationUnitScopeLevelOU" runat="server"
                            ImageUrl="../Image/Component_Search.png" OnClick="imgbtnOrganizationUnitScopeLevel_OU_click" />
                        <asp:HiddenField ID="hdfOrganizationUnitIDScopeLevelOU" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtOrganizationUnitScopeLevelOU" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlScopeLevel_WH" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblWarehouseScopeLevelWH" runat="server" Text="Warehouse" Visible="false"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtWarehouseCodeScopeLevelWH" Visible="false"
                            TabIndex="8" AutoPostBack="true" OnTextChanged="txtWarehouseCodeScopeLevel_WH_TextChanged"
                            AutoCompleteType="Disabled" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnWarehouseScopeLevelWH" Visible="false" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnWarehouseScopeLevel_WH_click" />
                        <asp:HiddenField ID="hdfWarehouseIDScopeLevelWH" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtWarehouseScopeLevelWH" runat="server" SkinID="Logistic_Text_ReadOnly" Visible="false"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlAdjustmentType" runat="server">
            <table class="PanelTable_1">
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
                        <asp:Label ID="lblPhysicalInventory" runat="server" Text="Physical inv. plan no."></asp:Label>
                    </td>
                    <td colspan="1">
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPhysicalInventoryCode" TabIndex="9"
                            AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtPhysicalInventoryCode_TextChanged">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnPhysicalInventoryPlan" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnPhysicalInventoryPlan_Clicked" />
                        <asp:HiddenField ID="hdfPhysicalInventoryID" runat="server" />
                        <asp:HiddenField ID="hdfReferenceID" runat="server" />
                    </td>
                    <td>
                        <asp:Label ID="lblAdjustmentType" runat="server" Text="Adjustment type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadComboBox ID="cmbAdjustmentType" runat="server" SkinID="Logistic_Combo_Max"
                            TabIndex="10">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblAdjustmentCategory" runat="server" Text="Adjustment category" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadComboBox ID="cmbAdjustmentCategory" runat="server" SkinID="Logistic_Combo_Max"
                            TabIndex="11">
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <%--<asp:Panel ID="pnlPhysicalInventoryPlan" runat="server" Visible="true">
            <table class="PanelTable_1">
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
                </tr>
            </table>
        </asp:Panel>--%>
        <asp:Panel ID="pnlCompanyWithGrid" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                        <asp:Label ID="lblSelectionTypeCompanyWithGrid" runat="server" Text="Selection type"
                            SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionTypeCompany" runat="server" AutoPostBack="true"
                            SkinID="Logistic_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeCompany_SelectedIndexChanged"
                            TabIndex="4">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblCompanyWithGrid" runat="server" Text="Company"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtCompanyCodeWithGrid" TabIndex="8"
                            AutoPostBack="true" OnTextChanged="txtCompanyCodeWithGrid_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnCompanyWithGrid" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnCompanyWithGrid_click" />
                        <asp:HiddenField ID="hdfCompanyIDWithGrid" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtCompanyWithGrid" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="8">
                        <telerik:RadGrid ID="grdCompany" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdCompany_PreRender" AllowMultiRowEdit="true" Height="300px" TabIndex="10">
                            <MasterTableView EditMode="InPlace">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdCompany_ToggleRowSelection"
                                                AutoPostBack="True" />
                                        </ItemTemplate>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdCompany_ToggleSelectedState"
                                                AutoPostBack="True" />
                                        </HeaderTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn DataField="CompanyID" UniqueName="CompanyID" Visible="false"
                                        NumericType="Number" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" DataType="System.String"
                                        HeaderStyle-Width="100px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                        DataType="System.String" HeaderStyle-Width="200px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderStyle-Width="200px" DataField="Description1" HeaderText="Description (Org. Lang.)"
                                        DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling SaveScrollPosition="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <td colspan="8" align="right" style="padding-right: 3%">
                        <asp:Button ID="btnGetDetailCompany" runat="server" Text="Get Detail" CssClass="Button"
                            ValidationGroup="GetValidation" OnClick="btnGetDetailCompany_Click" CommandName="GetDetail"
                            TabIndex="7" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlBr1" runat="server" Visible="false">
            <br />
        </asp:Panel>
        <asp:Panel ID="pnlBr2" runat="server" Visible="false">
            <br />
        </asp:Panel>
        <asp:Panel ID="pnlItemInformation" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                        <asp:Label ID="lblItemType" runat="server" Text="Item type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemTypeCode" TabIndex="17"
                            AutoPostBack="true" OnTextChanged="txtItemTypeCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemType" runat="server" OnClick="imgbtnItemType_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemTypeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemType" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItemGroup" runat="server" Text="Item group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemGroupCode" TabIndex="18"
                            AutoPostBack="true" OnTextChanged="txtItemGroupCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemGroup" runat="server" OnClick="imgbtnItemGroup_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemGroupID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemGroup" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblItemCategory" runat="server" Text="Item category"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCategoryCode" TabIndex="19"
                            AutoPostBack="true" OnTextChanged="txtItemCategoryCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemCategory" runat="server" OnClick="imgbtnItemCategory_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemCategoryID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItemCategory" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSelectionTypeItem" runat="server" Text="Selection type" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbSelectionTypeItem" runat="server" AutoPostBack="true"
                            SkinID="Logistic_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeItem_SelectedIndexChanged"
                            TabIndex="20">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCode" TabIndex="21" AutoCompleteType="Disabled"
                            AutoPostBack="true" OnTextChanged="txtItemCode_TextChanged" runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItem" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnItem_Click" />
                        <asp:HiddenField ID="hdfItemID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtItem" runat="server" SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="8">
                        <telerik:RadGrid ID="grdItemInformation" runat="server" SkinID="Logistic_Grid_Without_Height_NoAddRow"
                            OnPreRender="grdItemInformation_PreRender" AllowMultiRowEdit="true" Height="300px"
                            TabIndex="22" AllowCustomPaging="true" AllowPaging="true" PageSize="10" OnPageIndexChanged=" grdItemInformation_PageIndexChanged"
                            OnNeedDataSource="grdItemInformation_NeedDataSource">
                            <MasterTableView EditMode="InPlace">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center" HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridNumericColumn DataField="ItemID" UniqueName="ItemID" Visible="false"
                                        NumericType="Number" ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Item Code"
                                        DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Item"
                                        DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Item (Org. Lang.)"
                                        DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings>
                                <Scrolling SaveScrollPosition="true" EnableVirtualScrollPaging="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <td colspan="8" align="right" style="padding-right: 3%">
                        <asp:Button ID="btnGetDetailItem" runat="server" Text="Get Detail" CssClass="Button"
                            ValidationGroup="GetValidation" OnClick="btnGetDetailItem_Click" CommandName="GetDetail"
                            TabIndex="23" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlBr3" runat="server" Visible="false">
            <br />
        </asp:Panel>
        <asp:Panel ID="pnlGroupby" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblgroupby" runat="server" Text="Group by" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbgroupby" runat="server" SkinID="Logistic_Combo_Max" TabIndex="40"
                            AutoPostBack="true">
                            <%--OnSelectedIndexChanged="cmbgroupby_SelectedIndexChanged" --%>
                        </telerik:RadComboBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlDuration" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:RadioButton ID="optDuration" runat="server" GroupName="CallFromTo" Text="Duration"
                            AutoPostBack="true" OnCheckedChanged="optDurationOption_CheckedChanged" TextAlign="Right"
                            TabIndex="41" />
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox SkinID="Logistic_Combo_Max" ID="cmbDuration" runat="server"
                            AutoPostBack="true" OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged"
                            TabIndex="42">
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            OnCheckedChanged="optDurationOption_CheckedChanged" Text="Custom range" TextAlign="Right"
                            TabIndex="43" />
                    </td>
                    <td class="calendar">
                        <asp:TextBox ID="txtStartingDate" runat="server" ValidationGroup="SavingValidation"
                            AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                            TabIndex="44" />
                        <asp:Calendar ID="calStartingDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                            OnSelectionChanged="calStartingDate_SelectionChanged"></asp:Calendar>
                        <asp:PopupControlExtender ID="pceStartingDate" runat="server" TargetControlID="txtStartingDate"
                            PopupControlID="calStartingDate" BehaviorID="StartingDate" />
                    </td>
                    <td align="center">
                        <asp:Label ID="lblAND" runat="server" Text="And"></asp:Label>
                    </td>
                    <td class="calendar">
                        <asp:TextBox ID="txtEndingDate" runat="server" ValidationGroup="SavingValidation"
                            AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                            TabIndex="45" />
                        <asp:Calendar ID="calEndingDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                            OnSelectionChanged="calEndingDate_SelectionChanged"></asp:Calendar>
                        <asp:PopupControlExtender ID="pceEndingDate" runat="server" TargetControlID="txtEndingDate"
                            PopupControlID="calEndingDate" BehaviorID="EndingDate" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlCompareWith" runat="server">
            <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblCompareWith" runat="server" Text="Compare with">
                        </asp:Label>
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox ID="cmbCompareWith" runat="server" SkinID="Logistic_Combo_Max"
                            TabIndex="50">
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <%--<asp:CheckBox ID="chkCompareWith" runat="server" Text="Compare with" TabIndex="50"
                            AutoPostBack="true" OnCheckedChanged="chkCompareWith_CheckedChanged" />--%>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:RadioButton ID="optCWDuration" runat="server" AutoPostBack="true" GroupName="CWCallFromTo"
                            OnCheckedChanged="optCWOption_CheckedChanged" Text="Duration" TextAlign="Right"
                            TabIndex="51" />
                    </td>
                    <td colspan="3">
                        <telerik:RadComboBox SkinID="Logistic_Combo_Max" ID="cmbCWDuration" runat="server"
                            AutoPostBack="true" TabIndex="52" OnSelectedIndexChanged="cmbCWDuration_SelectedIndexChanged">
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:RadioButton ID="optCWCustomRange" runat="server" AutoPostBack="true" GroupName="CWCallFromTo"
                            Text="Custom range" TextAlign="Right" TabIndex="53" OnCheckedChanged="optCWOption_CheckedChanged" />
                    </td>
                    <td class="calendar">
                        <asp:TextBox ID="txtCWFromDate" runat="server" ValidationGroup="SavingValidation"
                            AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                            TabIndex="54" />
                        <asp:Calendar ID="calCWFromDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                            OnSelectionChanged="calCWFromDate_SelectionChanged"></asp:Calendar>
                        <asp:PopupControlExtender ID="pceCWFromDate" runat="server" TargetControlID="txtCWFromDate"
                            PopupControlID="calCWFromDate" BehaviorID="CWFromDate" />
                    </td>
                    <td align="center">
                        <asp:Label ID="lblCWAnd" runat="server" Text="And"></asp:Label>
                    </td>
                    <td class="calendar">
                        <asp:TextBox ID="txtCWToDate" runat="server" ValidationGroup="SavingValidation" AutoPostBack="true"
                            OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                            TabIndex="55" />
                        <asp:Calendar ID="calCWToDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                            OnSelectionChanged="calCWToDate_SelectionChanged"></asp:Calendar>
                        <asp:PopupControlExtender ID="pceCWToDate" runat="server" TargetControlID="txtCWToDate"
                            PopupControlID="calCWToDate" BehaviorID="CWToDate" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlAsOnDate" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                    </td>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblAsOnDate" runat="server" Text="As on date"></asp:Label>
                    </td>
                    <td class="calendar">
                        <asp:TextBox ID="txtAsOnDate" runat="server" ValidationGroup="SavingValidation" AutoPostBack="true"
                            OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Logistic_TextBox_For_Date"
                            TabIndex="55" />
                        <asp:Calendar ID="calAsOnDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                            OnSelectionChanged="calAsOnDate_SelectionChanged"></asp:Calendar>
                        <asp:PopupControlExtender ID="pceAsOnDate" runat="server" TargetControlID="txtAsOnDate"
                            PopupControlID="calAsOnDate" BehaviorID="AsOnDate" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlIndividualPages" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                        <asp:CheckBox ID="chkIndividualPages" runat="server" Text="Individual pages" TabIndex="46" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlIncludeZeroInformation" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                        <asp:CheckBox ID="chkIncludeZeroInformation" runat="server" Text="Include zero information"
                            TabIndex="47" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:CheckBox ID="chkincludeNonMovingItems" runat="server" Text="Include non-moving items"
                            TabIndex="48" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlItem" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                        <asp:CheckBox ID="chkIncludeItemCategoryInTheReport" runat="server" Text="Include item category in the report"
                            TabIndex="47" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:CheckBox ID="chkIncludeItemInTheReport" runat="server" Text="Include item in the report"
                            TabIndex="48" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlforstockitem" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                <%--<tr>
                    <td colspan="2">
                        <asp:CheckBox ID="ChkGrpCmpStk" runat="server" Text="Group companies stock" TabIndex="48"
                            AutoPostBack="true" OnCheckedChanged="ChkGrpCmpStk_OnCheckedChanged" />
                    </td>
                </tr>--%>
                <tr>
                    <td colspan="6">
                        <asp:CheckBox ID="ChkDspstk" runat="server" Text="Consider required date" AutoPostBack="true"
                            OnCheckedChanged="ChkDspstk_OnCheckedChanged" TabIndex="49" />
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbconsiderdays" runat="server"
                            AutoPostBack="true" TabIndex="50" Width="43%" Visible="false">
                        </telerik:RadComboBox>
                        &nbsp;
                        <asp:Label ID="lbldaysforconsideration" runat="server" Text=" days" Visible="false">
                        </asp:Label>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlIncludeSubGroupInformation" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                        <asp:CheckBox ID="chkIncludeSubGroupInReport" runat="server" Text="Include subgroup in report"
                            TabIndex="46" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlIncludeItemsInformation" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                        <asp:CheckBox ID="chkIncludeItemsInReports" runat="server" Text="Include items in report"
                            TabIndex="46" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlConsiderActualStock" runat="server" Visible="false">
            <table class="PanelTable_1">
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
                        <asp:CheckBox ID="chkConsiderActualStock" runat="server" Text="Consider actual stock"
                            TabIndex="46" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        OnClick="btnPrint_Click" Width="45px" CommandName="Print" TabIndex="48" ValidationGroup="SavingValidation" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="49" />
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
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvReport" runat="server" ControlToValidate="cmbReport"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReportType" runat="server" ControlToValidate="cmbReportType"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvWareHouseSL" runat="server" ControlToValidate="txtWarehouseCodeScopeLevel" Visible="false"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvOrganizationUnitSL" runat="server" ControlToValidate="txtOrganizationUnitCodeScopeLevel"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCompanySL" runat="server" ControlToValidate="txtCompanyCodeScopeLevel"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCompanyWithGrid" runat="server" ControlToValidate="txtCompanyCodeWithGrid"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvItemSL" runat="server" ControlToValidate="txtItemCodeScopeLevelWise"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvItem" runat="server" ControlToValidate="txtItemCode"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <%--<asp:RequiredFieldValidator ID="rqfvItemGroupOUWise" runat="server" ControlToValidate="txtItemGroupCodeOUWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        <%--<asp:RequiredFieldValidator ID="rqfvItemCategoryOUWise" runat="server" ControlToValidate="txtItemCategoryCodeOUWise"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        <asp:RequiredFieldValidator ID="rqfvScopeLevel" runat="server" ControlToValidate="cmbScopeLevel"
            Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvCompareWith" runat="server" ControlToValidate="cmbCompareWith"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <%--<asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="txtEndingDate"
            Enabled="true" ControlToCompare="txtStartingDate" Display="None" SetFocusOnError="True"
            ValidationGroup="SavingValidation" Operator="GreaterThanEqual"></asp:CompareValidator>--%>
    </asp:Panel>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    </form>
</body>
</html>
