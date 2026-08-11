<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MItem.aspx.cs" Inherits="DentaSoft.MaterialManagement.pg_mm_MItem"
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

    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("btnExport") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_PP_TDocuments(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID, varPageNameForUploadFiles, varPageID) {
                var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_Documents.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID + "&PageNameForUploadFiles=" + varPageNameForUploadFiles + "&PageID=" + varPageID, "rdWinLinkPage");
                oWnd.Cente
                ClientShow(oWnd);
            }
            function Open_ProcessMapping(varItemID, varItemCode, varItem, varProDepart) {
                var oWnd = radopen("../LinkForms/pg_MM_TProcessMapping.aspx?ItemID=" + varItemID + "&ProcessID=" + 0 + "&Code=" + varItemCode + "&Description=" + varItem + "&ProDepart=" + varProDepart, "RadWindow1");
                oWnd.Center();
            }
            function Open_ItemTaxMapping(varSSCID, varModuleID, varCode, varDesc) {
                var oWnd = radopen("../LinkForms/pg_MM_MItemTaxMapping.aspx?SSCID=" + varSSCID + "&ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDesc, "RadWindow1");
                oWnd.Center();
            }
            function Open_ItemConfiguration(varSSCID, varModuleID, varCode, varDesc) {
                var oWnd = radopen("../LinkForms/pg_MM_MItemConfiguration.aspx?SSCID=" + varSSCID + "&ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDesc, "RadWindow1");
                oWnd.Center();
            }
            function ValidationOnSACCode(txt) {
                debugger;
                var saccode = txt;
                var len = saccode.value.length;
                if (len == undefined || (len < 4 || len > 8)) {
                    saccode.focus();
                    saccode.value = "";
                    alert("HSN/SAC Code must be Minimum 4 and Maximum 8 digits only");
                    return false;
                }
            }
            function KeyPress(sender, args) {
                if (args.get_keyCharacter() == sender.get_numberFormat().DecimalSeparator) {
                    args.set_cancel(true);
                }
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmMItem" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="btnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="imgbtnItemCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlItemInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDescription">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtInvoiceDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfNumberingSystemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWeightVolumeRelevant" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWeightUnitofMeasureCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnWeightUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVolumeUOMCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgBtnVolumeUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWeightUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVolumeUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWeight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVolume" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWeightUnitofMeasureID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWeightUOMDecimalAllowed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblWeight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfVolumeUOMID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfVolumeUOMDecimalAllowed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblVolume" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                      
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtntemType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfNumberingSystemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWeightVolumeRelevant" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWeightUnitofMeasureCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnWeightUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVolumeUOMCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgBtnVolumeUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWeightUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVolumeUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWeight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVolume" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWeightUnitofMeasureID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWeightUOMDecimalAllowed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblWeight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfVolumeUOMID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfVolumeUOMDecimalAllowed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblVolume" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtntemCategory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                       
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnItemGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtItemSubGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtItemSubGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemSubGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemSubGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnItemSubGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtItemSubGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemSubGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemSubGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                          
                <telerik:AjaxSetting AjaxControlID="txtItemAccountGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtItemAccountGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemAccountGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemAccountGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgItemAccountGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtItemAccountGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemAccountGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfItemAccountGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtUnitofMeasureGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtUnitofMeasureGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUnitofMeasureGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUnitofMeasureGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgBtnUOMGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtUnitofMeasureGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUnitofMeasureGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUnitofMeasureGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtBaseUnitofMeasureCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBaseUnitofMeasureCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBaseUnitofMeasure" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBaseUnitofMeasureID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnBaseUOM">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBaseUnitofMeasureCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBaseUnitofMeasure" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBaseUnitofMeasureID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtWeightUnitofMeasureCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtWeightUnitofMeasureCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWeightUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWeightUnitofMeasureID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWeightUOMDecimalAllowed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWeight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblWeight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnWeightUOM">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtWeightUnitofMeasureCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWeightUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWeightUnitofMeasureID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWeightUOMDecimalAllowed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWeight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblWeight" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtVolumeUOMCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtVolumeUOMCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVolumeUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfVolumeUOMID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfVolumeUOMDecimalAllowed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVolume" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblVolume" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgBtnVolumeUOM">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtVolumeUOMCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVolumeUOM" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfVolumeUOMID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfVolumeUOMDecimalAllowed" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtVolume" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblVolume" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rbimgItemPhoto">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rbimgItemPhoto" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkTaxMapping">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpTaxMapping" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="grdUploadErrorDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUploadErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="chkDeactive">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="chkDeactive" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="fuBtnRemoveImg">
                    <UpdatedControls>                                           
                        <telerik:AjaxUpdatedControl ControlID="fuBtnRemoveImg" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="Myimg" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>



            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ITEM INFORMATION" CssClass="Screen_HeaderInformation"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder">
            <asp:Panel ID="pnlItemInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1"></td>
                        <td class="TD2"></td>
                        <td class="TD3"></td>
                        <td class="TD4"></td>
                        <td class="TD5"></td>
                        <td class="TD6"></td>
                        <td class="TD7"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemTypeCap" runat="server" Text="Item type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemTypeCode" TabIndex="1"
                                AutoCompleteType="Disabled" runat="server" AutoPostBack="true" OnTextChanged="txtItemTypeCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtntemType" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtntemType_click" />
                            <asp:HiddenField ID="hdfItemTypeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemType" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblNumberingSystemCap" runat="server" Text="Numbering system"></asp:Label>
                        </td>
                        <td>
                            <asp:HiddenField ID="hdfNumberingSystemID" runat="server" />
                            <asp:HiddenField ID="hdfWeightVolumeRelevant" runat="server" />
                            <telerik:RadTextBox ID="txtNumberingType" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemCategoryCap" runat="server" Text="Item category"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCategoryCode" TabIndex="2"
                                AutoCompleteType="Disabled" runat="server" OnTextChanged="txtItemCategoryCode_TextChanged"
                                AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtntemCategory" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtntemCategory_click" />
                            <asp:HiddenField ID="hdfItemCategoryID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemCategory" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkIsAsset" runat="server" Text="Is Asset" TabIndex="-1" />
                            <asp:CheckBox ID="chkHasAttributeDetail" runat="server" Text="Has attribute detail"
                                TabIndex="-1" AutoPostBack="true" Visible="false" OnCheckedChanged="chkHasAttributeDetail_CheckedChanged" />
                            <asp:CheckBox ID="chkPreExist" Visible="false" runat="server" Text="Deactivate" TabIndex="-1" />
                        </td>

                        <td>
                            <asp:Label ID="lblHSNcode" runat="server" Text="HSN/SAC Code" SkinID="RequiredField"></asp:Label>
                            &nbsp; &nbsp; 
                             <telerik:RadNumericTextBox
                                 MinValue="0"
                                 MaxValue="999999999"
                                 ID="txtHSNcode"
                                 runat="server"
                                 Width="106px"
                                 TabIndex="3" SkinID="Logistic_Text_WithoutWidth"
                                 onchange="ValidationOnSACCode(this)"
                                 AutoCompleteType="Disabled">
                                 <NumberFormat GroupSeparator="" DecimalDigits="0" AllowRounding="true" KeepNotRoundedValue="false" />
                                 <ClientEvents OnKeyPress="KeyPress" />
                             </telerik:RadNumericTextBox>






                        </td>

                    </tr>

                    <tr>
                        <td>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCostingLevel" Visible="false" runat="server" Text="Costing level"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" Visible="false" ID="cmbCostingLevel"
                                TabIndex="-1" runat="server">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvCostingLevel" Enabled="false" runat="server"
                                ControlToValidate="cmbCostingLevel" Display="None" ErrorMessage="*" SetFocusOnError="True"
                                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblClass" runat="server" Text="Item template" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtItemClassCode" Visible="false" ReadOnly="true" runat="server"
                                TabIndex="-1" SkinID="Logistic_Text_Mid" AutoCompleteType="Disabled" AutoPostBack="true"
                                OnTextChanged="txtItemClassCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgItemClass" Visible="false" Enabled="false"
                                runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgItemClass_click" />
                            <asp:RequiredFieldValidator ID="rqfvItemClassCode" Enabled="false" runat="server"
                                ControlToValidate="txtItemClassCode" Display="None" ErrorMessage="*" SetFocusOnError="True"
                                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemClassDescription" Visible="false" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfItemClassID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemCodeCap" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" AutoCompleteType="Disabled" ID="txtItemCode"
                                TabIndex="5" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItemCode_click" />
                        </td>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Logistic_Text" AutoCompleteType="Disabled"
                                AutoPostBack="true" OnTextChanged="txtDescription_TextChanged" TabIndex="6">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblLotSeriesControl" runat="server" Visible="false" Text="Lot/Series control"></asp:Label>
                            <asp:Label ID="lblLegacyCodeCap" runat="server" Text="Legacy code" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" Visible="false" ID="cmbLotSeriesControl"
                                TabIndex="-1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbLotSeriesControl_SelectedIndexChanged">
                            </telerik:RadComboBox>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtLegacyCode" AutoCompleteType="Disabled"
                                TabIndex="7" runat="server">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblInvoiceDescription" runat="server" Text="Invoice desc."></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtInvoiceDescription" runat="server" TabIndex="8" SkinID="Logistic_Text"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemGroupCode" runat="server" Text="Item group" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" AutoCompleteType="Disabled" ID="txtItemGroupCode"
                                TabIndex="9" runat="server" OnTextChanged="txtItemGroupCode_TextChanged" AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnItemGroup_click" />
                            <asp:HiddenField ID="hdfItemGroupID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemGroup" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblBatchlevel" runat="server" Text="Batch level" Visible="false" SkinID="RequiredField"></asp:Label>
                            <asp:Button ID="btnUpload" runat="server" Text="Upload Item Image" Height="23px" Visible="false"
                                BackColor="Bisque" />
                        </td>

                        <td>
                            <telerik:RadComboBox ID="cmbBatchlevel" Visible="false" runat="server" TabIndex="10"
                                SkinID="Logistic_Combo" AutoPostBack="true" OnSelectedIndexChanged="cmbBatchlevel_SelectedIndexChanged">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvBatchlevel" Enabled="false" runat="server" ControlToValidate="cmbBatchlevel"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            <telerik:RadBinaryImage ID="rbimgItemPhoto" runat="server" Width="50px" Height="50px"
                                AutoAdjustImageControlSize="false" Visible="false" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemSubGroup" runat="server" Text="Item Sub Group" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" AutoCompleteType="Disabled" ID="txtItemSubGroupCode"
                                TabIndex="9" runat="server" OnTextChanged="txtItemSubGroupCode_TextChanged" AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnItemSubGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="ImgbtnItemSubGroup_Click" />
                            <asp:HiddenField ID="hdfItemSubGroupID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemSubGroup" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkFIFOSystemAppliable" runat="server" Text="FIFOSystemAppliable" TabIndex="9" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkDeactive" runat="server" Text="Deactivate" TabIndex="10"
                                OnCheckedChanged="chkDeactive_CheckedChanged" AutoPostBack="true" Enabled="false" />
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblItemAccountGroupCode" runat="server" Text="Item a/c group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" AutoCompleteType="Disabled" ID="txtItemAccountGroupCode"
                                TabIndex="13" runat="server" AutoPostBack="true" OnTextChanged="txtItemAccountGroupCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgItemAccountGroupCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgItemAccountGroupCode_click" />
                            <asp:HiddenField ID="hdfItemAccountGroupID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtItemAccountGroup" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblItemMapping" Visible="true" runat="server" Text="Based On" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" Visible="true" ID="cmbItemMapping" TabIndex="15" runat="server">
                                <Items>
                                    <telerik:RadComboBoxItem Value="1" Text="Department" />
                                    <telerik:RadComboBoxItem Value="2" Text="Process" Selected="true" />

                                </Items>
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblLotNumberingType" Visible="false" runat="server" Text="Lot number system"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" Visible="false" ID="cmbLotNumberingType"
                                TabIndex="14" runat="server">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblUnitofMeasureGroup" runat="server" Text="UOM group"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" AutoCompleteType="Disabled" ID="txtUnitofMeasureGroupCode"
                                TabIndex="15" runat="server" OnTextChanged="txtUnitofMeasureGroupCode_TextChanged"
                                AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgBtnUOMGroup" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgBtnUOMGroup_click" />
                            <asp:HiddenField ID="hdfUnitofMeasureGroupID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtUnitofMeasureGroup" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblAttribute" Visible="true" runat="server" Text="Attribute"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" Visible="true" ID="cmbAttribute" TabIndex="15" runat="server">
                                <Items>
                                    <telerik:RadComboBoxItem Value="1" Text="" />
                                    <telerik:RadComboBoxItem Value="2" Text="Returnable" />
                                    <telerik:RadComboBoxItem Value="3" Text="Reusable" />
                                </Items>
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSerialNumberingType" runat="server" Visible="false" Text="Serial number system"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" Visible="false" ID="cmbSerialNumberingType"
                                TabIndex="16" runat="server">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblBaseUnitofMeasure" runat="server" Text="Base UOM" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" AutoCompleteType="Disabled" ID="txtBaseUnitofMeasureCode"
                                TabIndex="17" runat="server" OnTextChanged="txtBaseUnitofMeasureCode_TextChanged"
                                AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnBaseUOM" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnBaseUOM_click" />
                            <asp:HiddenField ID="hdfBaseUnitofMeasureID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtBaseUnitofMeasure" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblTotalStockCap" runat="server" Text="Allow Multiple Barcode"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtTotalStock" TabIndex="-1" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                                Visible="false" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                            <asp:CheckBox ID="chkMultipleBarcode" runat="server" Text="" TabIndex="-1" />
                        </td>
                        <td rowspan="3" style="text-align: center; display: none;">

                            <telerik:RadBinaryImage ID="rbiScanDocument" runat="server" AutoAdjustImageControlSize="false"
                                ImageAlign="AbsMiddle" ResizeMode="None" Height="80px" Width="100px" EnableViewState="true" />

                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;
                        </td>
                    </tr>

                    <tr>
                        <td style="display: none">
                            <asp:Label ID="lblWeightUOM" runat="server" Text="Weight UOM"></asp:Label>
                        </td>
                        <td style="display: none">
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" AutoCompleteType="Disabled" ID="txtWeightUnitofMeasureCode"
                                TabIndex="18" runat="server" OnTextChanged="txtWeightUnitofMeasureCode_TextChanged"
                                AutoPostBack="true">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnWeightUOM" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnWeightUOM_click" Enabled="false" />
                            <asp:HiddenField ID="hdfWeightUnitofMeasureID" runat="server" />
                            <asp:HiddenField ID="hdfWeightUOMDecimalAllowed" runat="server" />
                        </td>
                        <td colspan="2" style="display: none">
                            <telerik:RadTextBox ID="txtWeightUOM" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblWeight" runat="server" Text="Weight (Kg)"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtWeight" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                TabIndex="19" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label6" runat="server" Text="Item Status"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" Visible="true" ID="cmbItemStatus" TabIndex="16" runat="server">
                                <Items>
                                    <telerik:RadComboBoxItem Value="" Text="" />
                                    <telerik:RadComboBoxItem Value="Slow Moving" Text="Slow Moving" />
                                    <telerik:RadComboBoxItem Value="Standard Running" Text="Standard Running" />
                                    <telerik:RadComboBoxItem Value="Non Moving" Text="Non Moving" />
                                </Items>
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblMaterialType" runat="server" Text="Material Type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbMaterialType" runat="server" SkinID="Logistic_Combo"  TabIndex="17">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr style="display: none">
                        <td>
                            <asp:Label ID="lblVolumeUOM" runat="server" Text="Volume UOM"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtVolumeUOMCode" TabIndex="20"
                                AutoCompleteType="Disabled" OnTextChanged="txtVolumeUOMCode_TextChanged" AutoPostBack="true"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgBtnVolumeUOM" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgBtnVolumeUOM_click" Enabled="false" />
                            <asp:HiddenField ID="hdfVolumeUOMID" runat="server" />
                            <asp:HiddenField ID="hdfVolumeUOMDecimalAllowed" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtVolumeUOM" runat="server" SkinID="Logistic_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblVolume" runat="server" Text="Volume"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtVolume" runat="server" SkinID="Logistic_Text_Mid_AllowPositiveAndDecimal_4"
                                TabIndex="21" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPurchaseType" runat="server" Text="Purchase Type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td style="display: none">
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPurchaseType" runat="server" AutoCompleteType="Disabled"
                                TabIndex="19">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" Visible="true" ID="cmbPurchaseType" TabIndex="19" runat="server">
                                <Items>
                                    <telerik:RadComboBoxItem Value="0" Text="" />
                                    <telerik:RadComboBoxItem Value="1" Text="Local" />
                                    <telerik:RadComboBoxItem Value="2" Text="Import" />
                                    <telerik:RadComboBoxItem Value="3" Text="Inhouse" />
                                </Items>
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSupplierName" runat="server" Text="Supplier Name" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbSupplierName" runat="server" SkinID="Logistic_Combo" Filter="Contains"
                                TabIndex="19" DropDownWidth="300px">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblItemSubCatgory" runat="server" Text="Item Sub Category"></asp:Label>
                        </td>
                        <td>

                            <telerik:RadComboBox ID="cmbItemSubcategory" runat="server" SkinID="Logistic_Combo" Filter="Contains"
                                TabIndex="20">
                            </telerik:RadComboBox>

                        </td>
                    </tr>
                    <tr>

                        <td>
                            <asp:Label ID="lblOwnName" runat="server" Text="Own Name"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtOwnName" runat="server" AutoCompleteType="Disabled"
                                TabIndex="21">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblShowConsumptionTrend" runat="server" Text="Show Consumption Trend"></asp:Label>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkShowConsumptionTrend" runat="server" Text="" TabIndex="22" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPartNo" runat="server" Text="Article no."></asp:Label>
                        </td> 
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPartNo" AutoCompleteType="Disabled"
                                TabIndex="23" runat="server">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPacking" runat="server" Text="Packing"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPacking" runat="server" SkinID="Logistic_Text_Mid"
                                TabIndex="24" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                        </td>
                        <%--<td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtPacking" AutoCompleteType="Disabled"
                            TabIndex="23" runat="server">
                        </telerik:RadTextBox>
                    </td>--%>
                        <td>
                            <asp:Label ID="lblBrand" runat="server" Text="Brand"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtBrand" AutoCompleteType="Disabled"
                                TabIndex="25" runat="server">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text="Reorder Level Applicable"></asp:Label>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkReorderLevelApplicable" runat="server" Checked="true" TabIndex="26" />
                        </td>
                        <td>
                            <asp:Label ID="lblMRPPrice" runat="server" Text="MRP Price(Rs.)"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox TabIndex="27" ID="txtMRPPrice" runat="server" SkinID="Logistic_Text_Mid_AllowNegativeValues"
                                EnabledStyle-HorizontalAlign="Right" Width="126px" AutoCompleteType="Disabled">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td valign="top">
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox SkinID="Logistic_Text_Remark_WithoutWidth" ID="txtRemark" TabIndex="28"
                                runat="server" Width="78%">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr style="display: none">
                        <td>
                            <asp:Label ID="label3" runat="server" Text="Safety Stock (in Days)"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox TabIndex="29" ID="txtSafetyStockandinDays" runat="server" SkinID="Logistic_Text_Mid_AllowNegativeValues"
                                EnabledStyle-HorizontalAlign="Right" Width="126px" AutoCompleteType="Disabled">
                            </telerik:RadNumericTextBox>
                        </td>

                    </tr>


                </table>
            </asp:Panel>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label4" runat="server" Text="ITEM FILE UPLOAD INFORMATION" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <br />
                <asp:Panel ID="pnlUploadFile" runat="server" Style="display: table-row;">
                    <table>
                        <tr>
                            <td>
                                <asp:HyperLink ID="lnkbtnDownloadFileFormat" runat="server" SkinID="NoSkin" Font-Bold="true"
                                    Text="Download File Format" NavigateUrl="~/Import File/ItemMaster.xlsx">
                                </asp:HyperLink>
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:FileUpload ID="fuBtnUpload" runat="server" />
                            </td>
                            <td>
                                <asp:Button ID="btnAttached" runat="server" Text="Attach" CssClass="btn_LightBlue" OnClick="btnAttached_Click" />
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail" OnClick="lnkbtnViewErrorDetails_Click"
                                    Font-Bold="true">
                                </asp:LinkButton>
                            </td>


                            <td>
                                <asp:Label ID="Label5" runat="server" Text="Item Image" Style="text-align: center; font-weight: bold"></asp:Label>
                            </td>

                            <td>
                                <asp:FileUpload ID="fuBtnpath1" runat="server" Text="Browse" SkinID="Admin_FileUpload"
                                    accept=".png,jpg,jpeg" />
                            </td>
                            <td align="left">
                                <asp:Button ID="fuBtnUpload1" runat="server" CssClass="btn_LightBlue" Text="Attach & Save" OnClick="fuBtnUpload1_Click"
                                    ValidationGroup="SavingValidation1" />
                            </td>
                            
                            <td>
                                <a href="#" target="_blank" runat="server" id="Myimg" visible="false">View Image</a>
                            </td>
                            <td>
                                <asp:Button ID="fuBtnRemoveImg" runat="server" CssClass="btn_LightBlue" Text="Remove Image" 
                                    OnClick="fuBtnRemoveImg_Click" Visible="false" />
                                </td>
                            

                           <%-- <td>
                                <asp:FileUpload ID="FileUpload1" runat="server" Text="Browse" SkinID="Admin_FileUpload"
                                    accept=".png,jpg,jpeg" />
                            </td>
                            <td>
                                <asp:Button ID="Button1" runat="server" CssClass="btn_LightBlue" Text="Remove Image" 
                                    OnClick="Button1_Click" />
                                </td>--%>
                           
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Item Additional Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlItemAdditionalInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td style="width: 25%">
                                <asp:LinkButton ID="lnkbtnItemAvailibilityRule" Enabled="false" TabIndex="30" runat="server"
                                    Text="Item Availability Rule" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td style="width: 25%">
                                <asp:LinkButton ID="lnkbtnCompanyConfiguration" Enabled="false" runat="server" TabIndex="31"
                                    Text="Company Configuration" CssClass="Operation_Button" Visible="true"></asp:LinkButton>
                            </td>
                            <td style="width: 25%">
                                <asp:LinkButton ID="lnkbtnItemConfiguration" Enabled="false" runat="server" TabIndex="32"
                                    Text="Default Storage Configuration" CssClass="Operation_Button" Visible="true"></asp:LinkButton>
                            </td>
                            <td style="width: 25%">
                                <asp:LinkButton ID="lnkbtnItemReorderConfiguration" Enabled="false" TabIndex="33"
                                    Visible="true" runat="server" Text="Item Reorder Configuration" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnSalesInformation" Enabled="false" TabIndex="34" runat="server"
                                    Text="Sales Information" CssClass="Operation_Button" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnInquireStock" Enabled="false" TabIndex="35" runat="server"
                                    Text="Inquire Stock" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnItemLocking" runat="server" Enabled="false" TabIndex="36"
                                    Text="Item Locking" CssClass="Operation_Button" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnProcessMapping" runat="server" Enabled="false" TabIndex="37"
                                    Text="Process/Department Mapping" CssClass="Operation_Button" OnClick="lnkbtnProcessMapping_Click"></asp:LinkButton>

                                <%--<asp:LinkButton ID="lnkbtnProcessMapping" runat="server" ForeColor="Blue" Text="Process Mapping"
                                    OnClick="lnkbtnProcessMapping_Click"></asp:LinkButton>--%>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                    Visible="false" TabIndex="38" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnWarehouseManagementInformation" Enabled="false" TabIndex="39"
                                    Visible="false" runat="server" Text="Warehouse Mgmt. Information" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnConsumption" Enabled="false" runat="server" TabIndex="40"
                                    Visible="false" Text="Consumption" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnItemAttribute" Enabled="false" TabIndex="41" runat="server"
                                    Visible="false" Text="Item Attributes" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnPurchasingdata" Enabled="false" TabIndex="42" runat="server"
                                    Visible="false" Text="Purchasing Data" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnOUConfiguration" Enabled="false" runat="server" TabIndex="43"
                                    Visible="false" Text="OU Configuration" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnItemInherit" Enabled="false" TabIndex="44" runat="server"
                                    Visible="false" Text="Item Inherit" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnItemTaxMapping" Enabled="false" runat="server" TabIndex="45"
                                    Text="Item Tax Mapping" CssClass="Operation_Button" OnClick="lnkbtnItemTaxMapping_Click"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnItemConfigurationNew" Enabled="false" runat="server" TabIndex="46"
                                    Text="Item Configuration" CssClass="Operation_Button" OnClick="lnkbtnItemConfigurationNew_Click" ></asp:LinkButton>
                            </td>

                            <td>
                                <asp:LinkButton ID="lnkbtnUploadDocuments" Enabled="false" runat="server" TabIndex="46"
                                    Text="Upload Documents" CssClass="Operation_Button" ></asp:LinkButton>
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
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" TabIndex="46" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadTextBox ID="txtRecord" TabIndex="47" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                            AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" TabIndex="48" runat="server" OnClick="lnkbtnNext_Click"
                            Text=">" CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" TabIndex="49" OnClick="lnkbtnGo_Click"
                            Text="Go" CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right">
                    <telerik:RadComboBox SkinID="Logistic_Combo_Mid" Visible="true" ID="cmbReportType"
                        TabIndex="50" runat="server">
                    </telerik:RadComboBox>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" TabIndex="51" CssClass="Operation_Button"
                            Width="45px" OnClick="btnPrint_Click" CommandName="Print" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" TabIndex="52" ValidationGroup="SavingValidation"
                            CssClass="Operation_Button" Width="45px" OnClick="btnSave_Click" CommandName="Save" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" TabIndex="53" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" TabIndex="54" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" TabIndex="55" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" TabIndex="56" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" TabIndex="57" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" OnClick="btnLanguage_Click" />
                    </asp:Panel>
                </td>
            </tr>
        </table>

        <telerik:RadToolTip ID="tltpImportErrorDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="700px" Height="500px"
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
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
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
        <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Materials used in business operations are defined as items. The Maintain Item Details screen allows you to capture various characteristics and facets of materials such as a unique code, description, and classification namely, capital, kit, raw materials and finished goods. You can specify the purpose for which the item is used. The item may be used for purchase, sales, purchase and sales, or for any other purpose. The items can be used in specific functions based on the usage specified in this screen. You can define basic information like the UOM (Unit Of Measurement) of the item that is stocked, the warehouse in which the item is stocked, costing method. "></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <%--  <asp:Button runat="server" ID="btnPrevious" Style="display: none;" OnClick="lnkbtnPrevious_Click" />
    <asp:Button runat="server" ID="btnNext" Style="display: none;" OnClick="lnkbtnNext_Click" />
    <asp:Button runat="server" ID="btnGo" Style="display: none;" OnClick="lnkbtnGo_Click" />--%>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvItemType" runat="server" ControlToValidate="txtItemTypeCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvItemCode" runat="server" ControlToValidate="txtItemCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSACCode" runat="server" ControlToValidate="txtHSNcode"
                Display="None" ErrorMessage="Please Provide HSN/SAC Code. " SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvItemGroup" runat="server" ControlToValidate="txtItemGroupCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvItemAccountGroupDescription" runat="server" ControlToValidate="txtItemAccountGroupCode"
                Visible="true" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvBaseUOM" runat="server" ControlToValidate="txtBaseUnitofMeasureCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvWeightUOM" runat="server" Enabled="false" ControlToValidate="txtWeightUnitofMeasureCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvWeight" runat="server" Enabled="false" ControlToValidate="txtWeight"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvVolumeUOM" runat="server" Enabled="false" ControlToValidate="txtVolumeUOMCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvVolume" runat="server" Enabled="false" ControlToValidate="txtVolume"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
             <asp:RequiredFieldValidator ID="rqfvMaterialType" runat="server" Enabled="false" ControlToValidate="cmbMaterialType"
                Display="None" ErrorMessage="Please Select Material Type." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvItemMapping" runat="server" ControlToValidate="cmbItemMapping"
                Display="None" ErrorMessage="Please Select Item Mapping." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

        </asp:Panel>
    </form>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

</body>
</html>
