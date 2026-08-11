<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MProduct.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MProduct" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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
            //function Open_Product_ItemMappedwindow(varProductID) {

            //    var oWnd = radopen("../LinkForms/pg_pp_MProduct_ItemMapping.aspx?ProductID=" + varProductID, "RadWindow1");
            //    oWnd.Center();
            //}
            function Open_Product_ItemMappedwindow(varProductID) {
                var oWnd = radopen("../LinkForms/pg_pp_MProduct_ItemMapping.aspx?ProductID=" + varProductID, "RadWindow1");
                oWnd.Center();
            }

            function Open_ProductTaxMapping(varSSCID, varModuleID, varCode, varDesc) {
                var oWnd = radopen("../LinkForms/pg_MM_MItemTaxMapping.aspx?SSCID=" + varSSCID + "&ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDesc, "RadWindow1");
                oWnd.Center();
            }

            function Open_MProduct_Digital_Model(varProductID) {
                var oWnd = radopen("../LinkForms/PP_MProduct_Digital_Model.aspx?ProductID=" + varProductID, "RadWindow1");
                oWnd.Center();
            }

            function Open_Warranty_Information(varProductID, varProductCode, varProductDescription) {

                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_MProduct_Warranty_Mapping.aspx?ModuleID=" + varProductID + "&Code=" + varProductCode + "&Description=" + varProductDescription, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);

            }

            function Open_pp_MProduct_PricelistCategory_Mappedwindow(varProductID, varCode, varDesc) {
                var oWnd = radopen("../ProductionPlanning1/pg_pp_MProduct_PricelistCategory_Mapping.aspx?ProductID=" + varProductID + "&Code=" + varCode + "&Description=" + varDesc, "RadWindow1");
                oWnd.Center();
            }

            function Open_Common_AddAdditionalInformationUser(varModuleID, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("../ProductionPlanning/pg_pp_MProduct_AddAdditionalInformation.aspx?ModuleID=" + varModuleID + "&SSCID=" + varModuleSoftwareSubcomponentID, "RadWindow1");
                ClientShow(oWnd);
            }


            function CheckAll() {
                $(document).ready(function () {
                    $('#cmbJobDesign_i0_chkSelectHeader').click(function (event) {  //on click 
                        if (this.checked) { // check select status
                            $('#cmbJobDesign_DropDown input').attr("checked", true);
                        } else {
                            $('#cmbJobDesign_DropDown input').removeAttr("checked");
                        }
                    });
                });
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



            //function Open_PP_MProduct_MaterialMappingwindow(varProductID) {
            //    var oWnd = radopen("../ProductionPlanning1/pg_PP_MProduct_MaterialMapping.aspx?ProductID=" + varProductID, "RadWindow1");
            //    oWnd.Center();
            //}

            function Open_PP_MProduct_MaterialMappingwindow(varProductID) {
                var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning1/pg_PP_MProduct_MaterialMapping.aspx?ProductID=" + varProductID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }


        </script>
        <script type="text/javascript">
            function KeyPress(sender, args) {
                if (args.get_keyCharacter() == sender.get_numberFormat().DecimalSeparator) {
                    args.set_cancel(true);
                }
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmProduct" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image2" runat="server" ImageUrl="../Image/Loading.gif" />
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="cmbDentalType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbStep" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>

                <telerik:AjaxSetting AjaxControlID="grdProcessPlanDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProductInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlToothInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTeethDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProductInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlToothInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTeethDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProductInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlToothInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTeethDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <%-- <telerik:AjaxUpdatedControl ControlID="cmbJobDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmdJobStageIDs" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%-- <telerik:AjaxSetting AjaxControlID="cmbJobDesign">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbJobDesign" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="cmdJobStageIDs">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmdJobStageIDs" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>



                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProductInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlToothInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTeethDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProductInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlToothInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbWarrantyCardTemplate" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="cmbQualityMeasuring" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProduteDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkIsDesigningProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkPrintWarrantyCard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkQualityMeasuring" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTeethDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalesCategory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProductInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlToothInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTeethDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProductInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlToothInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTeethDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProductInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlToothInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTeethDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProductInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlToothInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTeethDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProductInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlToothInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessPlanDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductBrandID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductBrandCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductBrand" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTeethDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProductGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProductGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductBrandID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductBrandCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductBrand" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProductGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProductGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="imgbtnProductBrandCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProductBrandID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductBrandCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductBrand" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProductBrandCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProductBrandID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductBrandCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductBrand" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProductCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProductCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProductCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProductCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAlloyCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfAlloyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlloyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlloy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnAlloy">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfAlloyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlloyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlloy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkAlloy">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="chkAlloy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkUsercanchange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnAlloy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAlloyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlloyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAlloy" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkIsDesigningProduct">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="chkIsDesigningProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProduteDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbHours" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblProduteDesign" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblHours" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtMinutes_Upload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtMinutes" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkSMS_Upload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkSMS_Download" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkPrintWarrantyCard">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="chkPrintWarrantyCard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbWarrantyCardTemplate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtwarrantyText" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblWarrantyCardTemplate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                    <telerik:AjaxSetting AjaxControlID="chkQualityMeasuring">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="chkQualityMeasuring" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbQualityMeasuring" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblQualityMeasuring" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

               
                <telerik:AjaxSetting AjaxControlID="chkSMS_Download">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblMinutes" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtMinutes" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkSMS_Upload">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblMinutes_Upload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtMinutes_Upload" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PRODUCT" SkinID="ScreenInformation"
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
            <asp:Panel ID="pnlProductInformation" runat="server">
                <div class="Control_Holder">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td style="width: 50%;">
                                <table>
                                    <tr>
                                        <td class="TD1">
                                            <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                                        </td>
                                        <td class="TD2">
                                            <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                                TabIndex="1">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                TabIndex="-1" OnClick="imgbtnCode_Click" />
                                        </td>
                                        <td class="TD3">
                                            <asp:Label ID="lblSalesCategory" runat="server" Text="Sales Category" SkinID="RequiredField"></asp:Label>

                                        </td>
                                        <td class="TD4">
                                            <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbSalesCategory" runat="server" TabIndex="2">
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                                        </td>
                                        <td colspan="3">
                                            <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Pages_Text" AutoCompleteType="Disabled"
                                                TabIndex="2">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label3" runat="server" Text="Legacy Code" SkinID="RequiredAndUniqueField"></asp:Label>
                                        </td>
                                        <td colspan="3">
                                            <telerik:RadTextBox ID="txtLegacyCode" runat="server" SkinID="Pages_Text" AutoCompleteType="Disabled"
                                                TabIndex="2">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDescriptionOtherLan" runat="server" Text="Description(Other_Lang.)" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td colspan="3">
                                            <telerik:RadTextBox ID="txtDescriptionOtherLang" runat="server" SkinID="Pages_Text" AutoCompleteType="Disabled"
                                                TabIndex="2">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblProductGroupCode" runat="server" Text="Product grp" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtProductGroupCode" runat="server" SkinID="Pages_Text_Mid"
                                                AutoPostBack="true" OnTextChanged="txtProductGroupCode_TextChanged" AutoCompleteType="Disabled"
                                                TabIndex="3">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnProductGroupCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                TabIndex="-1" OnClick="imgbtnProductGroupCode_Click" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtProductGroup" runat="server" SkinID="Pages_Text_ReadOnly"
                                                AutoCompleteType="Disabled" TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfProductGroupID" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblProductCategoryCode" runat="server" Text="Product cat." SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtProductCategoryCode" runat="server" SkinID="Pages_Text_Mid"
                                                AutoPostBack="true" OnTextChanged="txtProductCategoryCode_TextChanged" AutoCompleteType="Disabled"
                                                TabIndex="4">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnProductCategoryCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                TabIndex="-1" OnClick="imgbtnProductCategoryCode_Click" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtProductCategory" runat="server" SkinID="Pages_Text_ReadOnly"
                                                AutoCompleteType="Disabled" TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfProductCategoryID" runat="server" />
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>
                                            <asp:Label ID="lblProductBrandCode" runat="server" Text="Brand"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtProductBrandCode" runat="server" SkinID="Pages_Text_Mid"
                                                AutoPostBack="true" OnTextChanged="txtProductBrandCode_TextChanged" AutoCompleteType="Disabled"
                                                TabIndex="5">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnProductBrandCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                TabIndex="-1" OnClick="imgbtnProductBrandCode_Click" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtProductBrand" runat="server" SkinID="Pages_Text_ReadOnly"
                                                AutoCompleteType="Disabled" TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfProductBrandID" runat="server" />
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkAlloy" runat="server" Text="Reqd. alloy" AutoPostBack="True"
                                                OnCheckedChanged="chkAlloy_CheckedChanged" TabIndex="6" />
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtAlloyCode" runat="server" AutoPostBack="true"
                                                OnTextChanged="txtAlloyCode_TextChanged" AutoCompleteType="Disabled" TabIndex="6">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnAlloy" runat="server" ImageUrl="../Image/Component_Search.png"
                                                TabIndex="-1" OnClick="imgbtnAlloy_Click" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" ID="txtAlloy" runat="server" AutoCompleteType="Disabled"
                                                TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfAlloyID" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3">
                                            <asp:CheckBox ID="chkUsercanchange" runat="server" TabIndex="8" />
                                            <asp:Label ID="lblUsercanchange" runat="server" Text="User can change alloy information in job entry"></asp:Label>
                                        </td>


                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkDonotCountUnitinInvoice" runat="server" Text="Do not Count Unit in Invoice Charge as per arch" TabIndex="13" />
                                        </td>

                                        <td colspan="2">
                                            <asp:Label ID="Label4" runat="server" Text="Restoration Type" SkinID="RequiredField"></asp:Label>&nbsp;
                                            &nbsp;&nbsp;
                                            <telerik:RadComboBox ID="cmbRestorationType" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                                Width="130px" TabIndex="14">
                                            </telerik:RadComboBox>
                                        </td>


                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkQualityMeasuring" runat="server" Text="Apply Quality Measuring" TabIndex="10"
                                                AutoPostBack="true" OnCheckedChanged="chkQualityMeasuring_CheckedChanged" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblQualityMeasuring" runat="server" Text="Quality Measuring"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox ID="cmbQualityMeasuring" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                                Width="120px" TabIndex="11">
                                            </telerik:RadComboBox>
                                        </td>
                                         <%--<td>    
                                             <asp:Label ID="Label7" runat="server" Text="Treatment Duration"></asp:Label>
                                        </td>--%>
                                    </tr>
                                   


                                    <%-- <td colspan="2">
                                <asp:Label ID="Label5" runat="server" Text="JobDesignType" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadComboBox ID="cmbJobDesign" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="50px" TabIndex="13">
                                </telerik:RadComboBox>
                            </td>--%>
                        </tr>
                        <tr>
                            </table>
                    </td>
                            <td style="width: 50%;" valign="top">
                                <table border="0">
                                    <tr>
                                        <td class="TD1"></td>
                                        <td class="TD2"></td>
                                        <td class="TD4"></td>
                                        <td class="TD2"></td>
                                        <td class="TD5"></td>
                                        <td class="TD6"></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkIsPremium" runat="server" Text="Is Premium" TabIndex="7" />
                                        </td>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkSkipSMS" runat="server" Text="Skip SMS" TabIndex="15" />
                                        </td>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkSkipEmail" runat="server" Text="Skip Email" TabIndex="16" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkPrintWarrantyCard" runat="server" Text="Print Warranty Card" TabIndex="10"
                                                AutoPostBack="true" OnCheckedChanged="chkPrintWarrantyCard_CheckedChanged" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblWarrantyCardTemplate" runat="server" Text="Warranty Card Template & Label"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox ID="cmbWarrantyCardTemplate" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                                Width="120px" TabIndex="11">
                                            </telerik:RadComboBox>
                                        </td>
                                        <%--<td colspan="2">
                                            <asp:CheckBox ID="chkUnlimitedUnits" runat="server" Text="Unlimited Units" TabIndex="14" />
                                        </td>--%>
                                        <td colspan="3">

                                            <telerik:RadTextBox ID="txtwarrantyText" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkSkipProcess" runat="server" Text="Skip Process" TabIndex="12" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblMaxPoint" runat="server" Text="Max Point"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtMaxPoint" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="116px" TabIndex="13" MaxLength="3" MaxValue="100" MinValue="1">
                                            </telerik:RadNumericTextBox>
                                        </td>



                                    </tr>
                        </tr>

                        <tr>
                            <td colspan="2">
                                <asp:CheckBox ID="chkIsDesigningProduct" runat="server" Text="Is Designing Product" TabIndex="8"
                                    AutoPostBack="true" OnCheckedChanged="chkIsDesigningProduct_CheckedChanged" />
                            </td>
                            <td>
                                <asp:Label ID="lblProduteDesign" runat="server" Text="Service Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbProduteDesign" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="120px" TabIndex="9">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblHours" runat="server" Text="Hours"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbHours" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="50px" TabIndex="9">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:CheckBox ID="chkSMS_Download" runat="server" Text="SMS_Download" TabIndex="8"
                                    AutoPostBack="true" OnCheckedChanged="chkSMS_Download_CheckedChanged" />
                            </td>

                            <td>
                                <asp:Label ID="lblMinutes" runat="server" Text="Minutes"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtMinutes" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="116px" TabIndex="13" MaxLength="4" MaxValue="9999" NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="">
                                </telerik:RadNumericTextBox>
                            </td>
                            <td colspan="2">
                                <asp:CheckBox ID="chkExcludeInInvoice" runat="server" Text="Exclude In Invoice" TabIndex="8"
                                    AutoPostBack="true" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:CheckBox ID="chkSMS_Upload" runat="server" Text="SMS_Upload" TabIndex="8"
                                    AutoPostBack="true" OnCheckedChanged="chkSMS_Upload_CheckedChanged" />
                            </td>
                            <td>
                                <asp:Label ID="lblMinutes_Upload" runat="server" Text="Minutes"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtMinutes_Upload" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="116px" TabIndex="13" MaxLength="4" MaxValue="9999" NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="">
                                </telerik:RadNumericTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:CheckBox ID="chkbxDeactivate" runat="server" Text="Deactivate" TabIndex="14" />
                            </td>
                            <td colspan="2">
                                <asp:CheckBox ID="chkbxSupplierWarrantyCard" runat="server" Text="Apply Supplier Warranty Card" TabIndex="15" />
                            </td>
                            <td colspan="3">
                                <asp:Label ID="lblMaxDiscountPercentage" runat="server" Text="Max Discount Percentage" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtMaxDiscountPercentage" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="40px" TabIndex="13" MaxValue="100" MinValue="0">
                                </telerik:RadNumericTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:CheckBox ID="chkbxRequiredShared" runat="server" Text="Required Shade" TabIndex="16" />
                            </td>
                            <td>
                                <asp:Label ID="lblProductType" runat="server" Text="Product Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbProductType" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="120px" TabIndex="11">
                                </telerik:RadComboBox>
                            </td>
                            <td colspan="3">
                                <asp:Label ID="lblHSNcode" runat="server" Text="HSN/SAC Code"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox MinValue="0" MaxValue="99999999" ID="txtHSNcode" runat="server"
                                    TabIndex="3" SkinID="Pages_Text_Mid_WithoutWidth" Width="60px"
                                    AutoCompleteType="Disabled" onchange="ValidationOnSACCode(this)" ClientEvents-OnKeyPress="KeyPress">
                                    <NumberFormat GroupSeparator="" DecimalDigits="0" AllowRounding="true" KeepNotRoundedValue="false" />
                                    <%--<ClientEvents OnKeyPress="KeyPress" />--%>
                                </telerik:RadNumericTextBox>
                            </td>


                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:CheckBox ID="chkDoNotPrintonJobCart" runat="server" Text="Do Not Print on JobCart" TabIndex="12" />
                            </td>
                            <td>
                                <asp:Label ID="lblDentalType" runat="server" Text="Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDentalType" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="120px" TabIndex="13" AutoPostBack="true" OnSelectedIndexChanged="cmbDentalType_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblStep" runat="server" Text="Stage"></asp:Label>
                            </td>
                            <td>
                                <%-- Pages_Combo_WithoutWidth--%>
                                <telerik:RadComboBox ID="cmbStep" SkinID="Pages_Combo" TabIndex="18" runat="server" DropDownWidth="80px">
                                </telerik:RadComboBox>
                            </td>

                        </tr>



                        <tr>
                            <td>
                                <asp:Label ID="Label6" runat="server" Text="Job Stage"></asp:Label></td>
                            <td>
                                <telerik:RadComboBox ID="cmdJobStageIDs" runat="server" DropDownWidth="200px" Height="190px" SkinID="Pages_Combo"
                                    TabIndex="4" HighlightTemplatedItems="true" MarkFirstMatch="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkcmdJobStageIDs" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblcmdJobStageIDs" runat="server" Text='<%# Eval("JobStageID")%>' Visible="false"></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label5" runat="server" Text="Job Design" SkinID="RequiredField"></asp:Label></td>
                            <td>
                                <telerik:RadComboBox ID="cmbJobDesign" runat="server" DropDownWidth="200px" Height="190px" Width="120px" SkinID="Pages_Combo_WithoutWidth"
                                    TabIndex="4" HighlightTemplatedItems="true" MarkFirstMatch="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkJobDesign" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblJobDesignID" runat="server" Text='<%# Eval("JobDesignID")%>' Visible="false"></asp:Label>
                                                </td>


                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td colspan="2">
                                <asp:CheckBox ID="chkUnlimitedUnits" runat="server" Text="Unlimited Units" TabIndex="14" />
                            </td>

                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Label ID="lblTreatmentDuration" runat="server" Text="Treatment Duration(Days)"></asp:Label>
                                </td>
                            <td>                           
                            <telerik:RadNumericTextBox ID="txtTreatmentDuration" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="50px" TabIndex="13" MaxLength="2" MaxValue="99" MinValue="1" NumberFormat-DecimalDigits="0">
                                            </telerik:RadNumericTextBox>
                                 </td>
                        </tr>
                    </table>
                    </td>
                    </tr>
                    </table>
                </div>
            </asp:Panel>
        </div>

        <div class="Control_Holder_Head">
            <asp:Panel ID="pnlTeethDetails" runat="server">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblTeethDetail" runat="server" Text="Teeth Detail" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td style="width: 50%;">
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td>&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblRT" runat="server" Text="R.T."></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth1" runat="server" Text="8"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth2" runat="server" Text="7"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth3" runat="server" Text="6"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth4" runat="server" Text="5"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth5" runat="server" Text="4"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth6" runat="server" Text="3"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth7" runat="server" Text="2"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth8" runat="server" Text="1"></asp:Label>
                                        </td>
                                        <td style="width: 1%" rowspan="7" valign="top">
                                            <asp:Image ID="imgborder1" ImageUrl="../Image/Page_Left_Border.gif" runat="server"
                                                Width="10px" Height="90px" ImageAlign="AbsMiddle" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth9" runat="server" Text="1"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth10" runat="server" Text="2"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth11" runat="server" Text="3"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth12" runat="server" Text="4"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth13" runat="server" Text="5"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth14" runat="server" Text="6"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth15" runat="server" Text="7"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth16" runat="server" Text="8"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblLT" runat="server" Text="L.T."></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" style="width: 5.5%">&nbsp;
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth1" runat="server" TabIndex="8" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth2" runat="server" TabIndex="9" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth3" runat="server" TabIndex="10" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth4" runat="server" TabIndex="11" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth5" runat="server" TabIndex="12" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth6" runat="server" TabIndex="13" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth7" runat="server" TabIndex="14" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth8" runat="server" TabIndex="15" />
                                        </td>
                                        <%--<td width="1%" style="background: url(../Image/Page_Left_Border.gif) repeat-y left;">
                                </td>--%>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth9" runat="server" TabIndex="16" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth10" runat="server" TabIndex="17" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth11" runat="server" TabIndex="18" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth12" runat="server" TabIndex="19" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth13" runat="server" TabIndex="20" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth14" runat="server" TabIndex="21" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth15" runat="server" TabIndex="22" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth16" runat="server" TabIndex="23" />
                                        </td>
                                        <td align="center" style="width: 5.5%">&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="9" valign="middle" align="right">
                                            <asp:Image ID="Image1" ImageUrl="../Image/Page_Top_Border.gif" runat="server" Height="10px"
                                                Width="100%" ImageAlign="AbsMiddle" />
                                        </td>
                                        <td colspan="9" valign="middle" align="left">
                                            <asp:Image ID="Image3" ImageUrl="../Image/Page_Top_Border.gif" runat="server" Height="10px"
                                                Width="100%" ImageAlign="AbsMiddle" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblRB" runat="server" Text="R.B."></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth17" runat="server" Text="8"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth18" runat="server" Text="7"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth19" runat="server" Text="6"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth20" runat="server" Text="5"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth21" runat="server" Text="4"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth22" runat="server" Text="3"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth23" runat="server" Text="2"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth24" runat="server" Text="1"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth25" runat="server" Text="1"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth26" runat="server" Text="2"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth27" runat="server" Text="3"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth28" runat="server" Text="4"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth29" runat="server" Text="5"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth30" runat="server" Text="6"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth31" runat="server" Text="7"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblTeeth32" runat="server" Text="8"></asp:Label>
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:Label ID="lblLB" runat="server" Text="L.B."></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" style="width: 5.5%">&nbsp;
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth17" runat="server" TabIndex="24" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth18" runat="server" TabIndex="25" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth19" runat="server" TabIndex="26" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth20" runat="server" TabIndex="27" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth21" runat="server" TabIndex="28" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth22" runat="server" TabIndex="29" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth23" runat="server" TabIndex="30" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth24" runat="server" TabIndex="31" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth25" runat="server" TabIndex="32" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth26" runat="server" TabIndex="33" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth27" runat="server" TabIndex="34" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth28" runat="server" TabIndex="35" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth29" runat="server" TabIndex="36" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth30" runat="server" TabIndex="37" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth31" runat="server" TabIndex="38" />
                                        </td>
                                        <td align="center" style="width: 5.5%">
                                            <asp:CheckBox ID="chkTeeth32" runat="server" TabIndex="39" />
                                        </td>
                                        <td align="center" style="width: 5.5%">&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="9"></td>
                                        <td colspan="5">
                                            <asp:CheckBox ID="chkSelectAll" runat="server" Text="Select/Deselect all" AutoPostBack="true"
                                                OnCheckedChanged="chkSelectAll_CheckedChanged" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td style="width: 50%;">&nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </asp:Panel>
        </div>

        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label2" runat="server" Text="Process Plan Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdProcessPlanDetail" runat="server" SkinID="Pages_Grid_Without_Height"
                                OnPreRender="grdProcessPlanDetail_PreRender" OnNeedDataSource="grdProcessPlanDetail_NeedDataSource"
                                OnItemCreated="grdProcessPlanDetail_ItemCreated" OnItemDataBound="grdProcessPlanDetail_ItemDataBound"
                                OnItemCommand="grdProcessPlanDetail_ItemCommand" Height="270px">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" TabIndex="40" CommandName="InitInsert"
                                            Text="Add new record" onkeydown="AddNewRow(grdProcessPlanDetail)">
                                        </asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblFixedColumnText" Text="Selected Process Plan : " runat="server"
                                        SkinID="No_Skin"></asp:Label>
                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                            InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn HeaderStyle-BorderStyle="Ridge" CommandName="Delete" HeaderText="Delete"
                                            ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg"
                                            UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                        <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" HeaderText="ProductID"
                                            DataType="System.Int32" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                            NumericType="Number" Visible="false" />
                                        <telerik:GridBoundColumn DataField="CaseType" UniqueName="CaseType"
                                            HeaderText="CaseType" HeaderStyle-Width="150px" Visible="false" DataType="System.String" />

                                        <telerik:GridDropDownColumn DataField="CaseTypeID" UniqueName="CaseTypeID#"
                                            HeaderText="Case Type" HeaderStyle-Width="100px" DataType="System.Byte" ListTextField="Description"
                                            ListValueField="CaseTypeID" DataSourceID="dsCaseTypeID" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" />

                                        <telerik:GridNumericColumn DataField="ProcessPlanID" UniqueName="ProcessPlanID#"
                                            HeaderText="ProcessPlanID" DataType="System.Int32" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Bold="true" NumericType="Number" Visible="false" />
                                        <telerik:GridBoundColumn DataField="ProcessPlanCode" UniqueName="ProcessPlanCode@"
                                            HeaderText="Process Plan Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="ProcessPlan" UniqueName="ProcessPlan$" HeaderText="Process Plan"
                                            DataType="System.String" HeaderStyle-Width="180px" ItemStyle-Width="250px" />
                                        <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                            HeaderText="OrganizationUnitID" DataType="System.Int32" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Bold="true" NumericType="Number" Visible="false" />
                                        <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode@"
                                            HeaderText="Organization Unit Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="false" />
                                        <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit" HeaderText="Organization Unit"
                                            DataType="System.String" HeaderStyle-Width="180px" ItemStyle-Width="180px" />
                                        <telerik:GridCheckBoxColumn DataField="IsDefault" UniqueName="IsDefault" HeaderText="Default"
                                            DataType="System.Boolean" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnProductMapped" runat="server" Text="Item Mapping"
                                    CssClass="Operation_Button" OnClick="lnkbtnProductMapped_Click" Visible="false"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnPricelistCategroyMapping" runat="server" Text="Product Price list Category Mapping"
                                    CssClass="Operation_Button" OnClick="lnkbtnPricelistCategroy_Click" Visible="false"></asp:LinkButton></td>
                            <%-- <td style="width: 25%"></td>--%>
                            <td>
                                <asp:LinkButton ID="lnkbtnProductMaterialMapping" runat="server" Text="Product Material Mapping"
                                    CssClass="Operation_Button" OnClick="lnkbtnProductMaterialMapping_Click" Visible="false"></asp:LinkButton></td>
                            <td></td>
                            <td>
                                <asp:LinkButton ID="lnkbtnAddAdditionalInformation" runat="server" Text=" Add Additional Remark" CssClass="Operation_Button"
                                    Visible="false" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnAddWarrantyInformation" runat="server" Text=" Add Warranty Information" CssClass="Operation_Button"
                                    Visible="false" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnProductDigitalModel" runat="server" Text="Product Digital Model" CssClass="Operation_Button"
                                    OnClick="lnkbtnProductDigitalModel_Click"
                                    Visible="false" />
                            </td>


                            <td>
                                <asp:LinkButton ID="lnkbtnProductTaxMapping" Enabled="false" runat="server" Visible="false"
                                    Text="Product Tax Mapping" CssClass="Operation_Button" OnClick="lnkbtnProductTaxMapping_Click"></asp:LinkButton>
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
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="48"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="49">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="50"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="51"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="42" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="43" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="44" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="45" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="46" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="47" />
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
                <tr>
                    <td align="right">
                        <asp:Label ID="lblBooksIDCap" runat="server" Text="Books ID : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblBooksID" runat="server"></asp:Label>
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
                    <asp:Label ID="lblUserInformation" runat="server" Text=""></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:SqlDataSource ID="dsCaseTypeID" runat="server" OnInit="dsCaseTypeID_Init"></asp:SqlDataSource>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvLegacyCode" runat="server" ControlToValidate="txtLegacyCode"
                Display="None" ErrorMessage="Please Provide Legacy Code" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

            <asp:RequiredFieldValidator ID="rqfvProductGroupCode" runat="server" ControlToValidate="txtProductGroupCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCategoryCode" runat="server" ControlToValidate="txtProductCategoryCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvcmbSalesCategory" runat="server" ControlToValidate="cmbSalesCategory"
                Display="None" ErrorMessage="Please Select Sales Category." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

            <asp:RequiredFieldValidator ID="rqfvDescriptionOtherLang" runat="server" ControlToValidate="txtDescriptionOtherLang"
                Display="None" ErrorMessage="Please Provide Description (Other Lang.)" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

            <asp:RequiredFieldValidator ID="rqfvType" runat="server" ControlToValidate="cmbDentalType"
                Display="None" ErrorMessage="Please Select Type." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

            <asp:RequiredFieldValidator ID="rqfvMaxDiscountPercentage" runat="server" ControlToValidate="txtMaxDiscountPercentage"
                Display="None" ErrorMessage="Please Provide Max Discount Percentage." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvStage" runat="server" ControlToValidate="cmbStage"
                Display="None" ErrorMessage="Please Select Stage." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
