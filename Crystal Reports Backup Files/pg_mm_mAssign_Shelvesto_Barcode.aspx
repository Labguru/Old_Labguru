<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_mAssign_Shelvesto_Barcode.aspx.cs"
    Inherits="DentaSoft.Reports.pg_mm_mAssign_Shelvesto_Barcode" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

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

                centerElementOnScreenGrouping($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


            function requestStart(sender, args) {
                if (args.get_eventTarget().indexOf("DownloadPDF") > 0)
                    args.set_enableAjax(false);
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("btnBarcodeExport") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreenGrouping($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_pg_AssignMultiple_Shelvesto_Barcode(varBarcodeNo, varBarcodeID, varBarcodeDetailID, varOrganizationUnitID, varUnAssignUnits, varPageOUID) {
                debugger;
                var oWnd = radopen("../Reports1/pg_mm_mAssignMultiple_Shelvesto_Barcode.aspx?BarcodeNo=" + varBarcodeNo + "&BarcodeID=" + varBarcodeID + "&BarcodeDetailID=" + varBarcodeDetailID + "&OrganizationUnitID=" + varOrganizationUnitID + "&UnAssignUnits=" + varUnAssignUnits + "&PageOUID=" + varPageOUID, "RadWindow1");
                oWnd.Center();
            }

            function centerElementOnScreenGrouping(element) {
                var scrollTop = document.body.scrollTop;
                var scrollLeft = document.body.scrollLeft;
                var viewPortHeight = document.body.clientHeight;
                var viewPortWidth = document.body.clientWidth;
                if (document.compatMode == "CSS1Compat") {
                    viewPortHeight = document.documentElement.clientHeight;
                    viewPortWidth = document.documentElement.clientWidth;
                    scrollTop = document.documentElement.scrollTop;
                    scrollLeft = document.documentElement.scrollLeft;
                }
                var topOffset = Math.ceil(viewPortHeight / 2 - element.offsetHeight / 2);
                var leftOffset = Math.ceil(viewPortWidth / 2 - element.offsetWidth / 2);
                var top = scrollTop + topOffset - 380;
                var left = scrollLeft + leftOffset - (-25);
                element.style.position = "absolute";
                element.style.top = top + "px";
                element.style.left = left + "px";
                var varOperationButtonTop = document.getElementById("pnlOperationButton_Top"); var varNavigationButtonTop = document.getElementById("pnlNavigationButton_Top"); var varOperationButton = document.getElementById("pnlOperationButton"); var varNavigationButton = document.getElementById("pnlNavigationButton"); if (varOperationButtonTop != null) { varOperationButtonTop.disabled = true; for (i = 0; i < varOperationButtonTop.children.length; i++) { if ((varOperationButtonTop.children[i].id) != "") { var varObject = document.getElementById(varOperationButtonTop.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.name = "1" } } } } if (varNavigationButtonTop != null) { varNavigationButtonTop.disabled = true; for (i = 0; i < varNavigationButtonTop.children.length; i++) { if ((varNavigationButtonTop.children[i].id) != "") { var varObject = document.getElementById(varNavigationButtonTop.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.lang = "1" } } } } if (varOperationButton != null) { varOperationButton.disabled = true; for (i = 0; i < varOperationButton.children.length; i++) { if ((varOperationButton.children[i].id) != "") { var varObject = document.getElementById(varOperationButton.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.name = "1" } } } } if (varNavigationButton != null) { varNavigationButton.disabled = true; for (i = 0; i < varNavigationButton.children.length; i++) { if ((varNavigationButton.children[i].id) != "") { var varObject = document.getElementById(varNavigationButton.children[i].id); if (varObject != null && varObject.disabled == false) { varObject.disabled = true; varObject.lang = "1" } } } }
            }
        </script>
        <style type="text/css">
            .button {
                background-color: #9a9681; /* Green */
                border: none;
                color: white;
                /*--padding: 16px 32px;*/
                text-align: center;
                text-decoration: none;
                display: inline-block;
                font-size: 11px;
                margin: 4px 2px;
                -webkit-transition-duration: 0.4s; /* Safari */
                transition-duration: 0.4s;
                cursor: pointer;
            }

            .button1 {
                background-color: white;
                color: black;
                border: 2px solid #9a9681;
            }

                .button1:hover {
                    background-color: #9a9681;
                    color: white;
                }

            .LinkEffect {
                color: Black;
                text-decoration: none;
            }

                .LinkEffect:hover {
                    font-size: large;
                    font-weight: bold;
                }
        </style>
    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmCustomerStatement" runat="server" defaultbutton="btnrdwinClose">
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
                        <%--<telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdItemConsumption">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnok" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optCustomRange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optCustomRange">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtItemGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdItemInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbShalves" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnok" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbTransitionType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbShalves" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTransitionTypeID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbShalves" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbShalves" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="fuBtnUpload" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbShalves" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbTransactionType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbShalves" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionNumber" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbShalves">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbShalves" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnok">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemConsumption" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="btnBarcodeExport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbShalves" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td>
                    <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Logistic_Combo_Without_Width"
                        AutoPostBack="true" OnSelectedIndexChanged="cmbOrganizationUnit_SelectedIndexChanged"
                        Width="180PX">
                    </telerik:RadComboBox>
                </td>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ASSIGN SHELVES TO BARCODE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <asp:Panel ID="PnlSearchCriteria" runat="server">
            <table class="PanelTable_1" border="0">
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
                        <asp:Label ID="lblTransitonType" runat="server" Text="Transaction type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbTransactionType" runat="server" TabIndex="1" DropDownWidth="190px"
                            OnSelectedIndexChanged="cmbTransactionType_SelectedIndexChanged" AutoPostBack="true">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text="" Selected="true" />
                                <telerik:RadComboBoxItem Value="5118" Text="Opening Stock" />
                                <telerik:RadComboBoxItem Value="5006" Text="Goods Receipt" />
                                <telerik:RadComboBoxItem Value="5043" Text="Stock Receipt" />
                                <telerik:RadComboBoxItem Value="5176" Text="Generate Kit" />
                                <telerik:RadComboBoxItem Value="12228" Text="Sale Return" />
                                <telerik:RadComboBoxItem Value="5201" Text="Consumption Return" />
                                <telerik:RadComboBoxItem Value="5206" Text="Miscellaneous Return" />
                                <%--Added by Sudhir--%>
                                <telerik:RadComboBoxItem Value="5203" Text="Asset Return" />
                                <telerik:RadComboBoxItem Value="5204" Text="Open Kit Item" />
                                <%--Added by Sudhir--%>
                                <telerik:RadComboBoxItem Value="5180" Text="Item Kit Return" />
                                <telerik:RadComboBoxItem Value="5207" Text="Produce Item" />
                                 <%--Added by Rupesh--%>
                                  <telerik:RadComboBoxItem Value="12044" Text="Supplier Direct Invoice" />
                               
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="Label3" runat="server" Text="Transaction Number"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtTransactionNumber" runat="server" TabIndex="2" ReadOnly="true">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Barcode No."></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtBarcodeNo" runat="server" TabIndex="3" AutoPostBack="true" OnTextChanged="txtBarcodeNo_TextChanged">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="Label4" runat="server" Text="Shelves Assign Status"></asp:Label>
                    </td>

                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbstatusShalves" runat="server" TabIndex="4">
                            <Items>
                                <telerik:RadComboBoxItem Value="1" Text="Assign" />
                                <telerik:RadComboBoxItem Value="2" Text="Not Assign" Selected="true" />
                                <telerik:RadComboBoxItem Value="3" Text="Both" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCode" TabIndex="5" AutoCompleteType="Disabled"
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
                    <td>
                        <asp:Label ID="lblItemType" runat="server" Text="Item type"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemTypeCode" TabIndex="4"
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
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemGroupCode" TabIndex="5"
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
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCategoryCode" TabIndex="6"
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
                        <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            CausesValidation="true" Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged"
                            TextAlign="Right" TabIndex="7" />
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbDuration" runat="server"
                            OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true"
                            TabIndex="6">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                            CausesValidation="true" Text="From" OnCheckedChanged="optCustomRange_CheckedChanged"
                            TextAlign="Right" TabIndex="8" />
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Logistic_DTP"
                            TabIndex="8">
                        </telerik:RadDatePicker>
                    </td>
                    <td>
                        <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Logistic_DTP" TabIndex="9">
                        </telerik:RadDatePicker>
                    </td>
                    <td style="display: none;">
                        <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                    </td>
                    <td style="display: none;">
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbStatus" runat="server">
                        </telerik:RadComboBox>
                    </td>
                    <td align="right">
                        <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_LightBlue" Text="Get Detail"
                            TabIndex="10" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                    </td>
                </tr>

                <tr>
                    <td>&nbsp;
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="Shelves"></asp:Label>
                    </td>

                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbShalves" runat="server" Filter="Contains">
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Button ID="btnok" runat="server" Text="Set Default Shelves All" OnClick="btnok_Click" TabIndex="23" class="button button1" ToolTip="Set all Shalves in Grid" />
                    </td>
                    <td></td>
                    <td>
                        <asp:Button ID="btnBarcodeExport" runat="server" Text="Export Barcode Details for Selected Shelves" OnClick="btnBarcodeExport_Click" TabIndex="24" CssClass="btn_LightBlue" ToolTip="Click to Export Barcode Details for Selected Shelves..." />
                    </td>

                </tr>

            </table>
        </asp:Panel>
        <br />
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Item Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel">
                    </asp:Label>
                </a>
            </h3>

            <asp:Panel ID="pnlUploadFile" runat="server" Style="display: table-row;">
                <table>
                    <tr>
                        <td>
                            <asp:HyperLink ID="lnkbtnDownloadFileFormat" runat="server" SkinID="NoSkin" Font-Bold="true"
                                Text="Download File Format" NavigateUrl="~/Import File/AssignShelvesToBarcode.xlsx">
                            </asp:HyperLink>
                        </td>
                        <td>&nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                        <td>
                            <asp:FileUpload ID="fuBtnUpload" runat="server" />
                        </td>
                        <td>
                            <asp:Button ID="btnAttached" runat="server" Text="Attach" CssClass="btn_LightBlue" OnClick="btnAttached_Click" ValidationGroup="SavingValidation" />
                        </td>
                        <td>&nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                        <td>
                            <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail" OnClick="lnkbtnViewErrorDetails_Click"
                                Font-Bold="true">

                            </asp:LinkButton>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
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
        <%--HR_Grid_Without_Height_WithPagging--%>
        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <br />


                    <asp:Label ID="lblNoOfRecord" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>

                    <telerik:RadGrid ID="grdItemConsumption" PageSize="50" runat="server" SkinID="Logistic_Grid_Without_Height"
                        Height="450px" AllowMultiRowEdit="True" OnPreRender="grdItemConsumption_PreRender"
                        OnItemDataBound="grdItemConsumption_ItemDataBound" HeaderStyle-VerticalAlign="Top"
                        GridLines="Both"
                        OnNeedDataSource="grdItemConsumption_NeedDataSource" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">
                        <ExportSettings FileName="Assign Shelves to Barcode">
                            <Excel FileExtension="xls" />
                        </ExportSettings>
                        <MasterTableView HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle" CommandItemDisplay="Top" GridLines="Both">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                    runat="server" OnClick="btnExport_Click" />
                            </CommandItemTemplate>
                            <Columns>

                                <telerik:GridCheckBoxColumn DataField="Delete"
                                    DataType="System.Boolean" HeaderStyle-VerticalAlign="Top"
                                    UniqueName="Delete" Visible="false" HeaderStyle-Width="100px" />
                                <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" DataType="System.Boolean"
                                    HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdItemConsumption_ToggleRowSelection" />
                                    </ItemTemplate>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="headerChkbox" runat="server" TabIndex="11" OnCheckedChanged="grdItemConsumption_ToggleSelectedState"
                                            AutoPostBack="True" />
                                    </HeaderTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="RowNum" HeaderText="Sr.No." DataType="System.Int32"
                                    UniqueName="RowNum" ReadOnly="true" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Top" />
                                <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID"
                                    Visible="false" NumericType="Number" DataType="System.Int32" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridNumericColumn DataField="RefDocSoftwareSubComponentID" UniqueName="RefDocSoftwareSubComponentID"
                                    Visible="false" NumericType="Number" DataType="System.Int32" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID"
                                    Visible="false" NumericType="Number" DataType="System.Int32" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridNumericColumn DataField="BarcodeID" UniqueName="BarcodeID"
                                    Visible="false" NumericType="Number" DataType="System.Int32" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridNumericColumn DataField="BarcodeDetailID" UniqueName="BarcodeDetailID"
                                    Visible="false" NumericType="Number" DataType="System.Int32" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="Source" HeaderText="Source" DataType="System.String"
                                    UniqueName="Source" ReadOnly="true" HeaderStyle-Width="120px" HeaderStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="BarcodeNo" HeaderText="Barcode No" DataType="System.String"
                                    UniqueName="BarcodeNo" ReadOnly="true" HeaderStyle-Width="120px" HeaderStyle-VerticalAlign="Top" />


                                <telerik:GridDropDownColumn DataField="ShelvesID" UniqueName="ShelvesID" HeaderText="Shelves" ItemStyle-VerticalAlign="Top"
                                    DataType="System.Int32" HeaderStyle-Width="200px" ListTextField="Description" ItemStyle-Width="80px"
                                    DataSourceID="dsShelves" ListValueField="ShelvesID" CurrentFilterFunction="Contains" CurrentFilterValue="True">
                                </telerik:GridDropDownColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="120px" HeaderText="Assign Multiple Shelves" DataField="AssignMultiple" ItemStyle-VerticalAlign="Top"
                                    UniqueName="AssignMultiple" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnAssignMultipleShelves" runat="server" CssClass="LinkEffect" ForeColor="#9a9681" Text="..." ItemStyle-VerticalAlign="Top" ToolTip="Click to Assign Multiple Shelves..."
                                            OnClick="lnkbtnAssignMultipleShelves_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>


                                <telerik:GridBoundColumn DataField="TransactionNumber" HeaderText="Transaction Number" DataType="System.String"
                                    UniqueName="TransactionNumber" ReadOnly="true" HeaderStyle-Width="130px" HeaderStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="TransactionDate" HeaderText="Transaction Date" UniqueName="TransactionDate" HeaderStyle-VerticalAlign="Top"
                                    HeaderStyle-Width="140px" Visible="true" ReadOnly="true" DataType="System.String" DataFormatString="{0:dd-MM-yyyy}">
                                </telerik:GridBoundColumn>
                                <telerik:GridNumericColumn DataField="ItemID" HeaderText="ItemID"
                                    NumericType="Number" DataType="System.Int32" UniqueName="ItemID"
                                    Visible="false" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="Code" HeaderText="Code" DataType="System.String"
                                    UniqueName="Code" ReadOnly="true" HeaderStyle-Width="100px" HeaderStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="Item" HeaderText="Item" HeaderStyle-VerticalAlign="Top"
                                    DataType="System.String" UniqueName="Item" ReadOnly="true" HeaderStyle-Width="250px" />
                                <telerik:GridBoundColumn DataField="HSN" HeaderText="HSN" DataType="System.Int64" HeaderStyle-VerticalAlign="Top"
                                    UniqueName="HSN" ReadOnly="true" HeaderStyle-Width="115px" DataFormatString="{0:#####0.00}" />
                                <telerik:GridBoundColumn DataField="BarcodeActualUnits" HeaderText="Barcode Actual Units" DataType="System.Int64"
                                    UniqueName="BarcodeActualUnits" ReadOnly="true" HeaderStyle-Width="80px" HeaderStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="BalanceUnits" HeaderText="Barcode Balance Units" DataType="System.Int64"
                                    UniqueName="BalanceUnits" ReadOnly="true" HeaderStyle-Width="80px" HeaderStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="Units" UniqueName="Units" ReadOnly="true" HeaderStyle-VerticalAlign="Top"
                                    HeaderText="Assigned Units" DataType="System.Decimal" HeaderStyle-Width="90px"
                                    DataFormatString="{0:#####0}" />

                                <telerik:GridBoundColumn DataField="AssignedBalanceUnits" UniqueName="AssignedBalanceUnits" ReadOnly="true"
                                    HeaderText="Assigned Balance Units" DataType="System.Decimal" HeaderStyle-Width="90px"
                                    DataFormatString="{0:#####0}" HeaderStyle-VerticalAlign="Top" />

                                <telerik:GridNumericColumn DataField="BarcodeshelvesID" UniqueName="BarcodeshelvesID"
                                    Visible="false" NumericType="Number" DataType="System.Int32" HeaderStyle-VerticalAlign="Top" />

                                <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridBoundColumn DataField="StorageLocation" UniqueName="StorageLocation" HeaderText="Storage Location"
                                    HeaderStyle-Width="150px" HeaderStyle-VerticalAlign="Top"
                                    DataType="System.String" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" DataType="System.String"
                                    UniqueName="ModifyBy" ReadOnly="true" HeaderStyle-Width="100px" HeaderStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="Modificationdate" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String"
                                    UniqueName="Modificationdate" ReadOnly="true" HeaderStyle-Width="140px" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridCheckBoxColumn DataField="AssignMultipleShelves" HeaderText="AssignMultipleShelves"
                                    DataType="System.Boolean" HeaderStyle-VerticalAlign="Top"
                                    UniqueName="AssignMultipleShelves" Visible="false" HeaderStyle-Width="100px" />
                                <telerik:GridNumericColumn DataField="EditnotAllowed" HeaderText="EditnotAllowed"
                                    DataType="System.Int16" HeaderStyle-VerticalAlign="Top"
                                    UniqueName="EditnotAllowed" Visible="false" HeaderStyle-Width="100px" />

                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="12" />

                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" CommandName="Print" TabIndex="11"
                            Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="12" Visible="true" OnClick="btnClear_Click" />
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
        <asp:SqlDataSource ID="dsShelves" runat="server" OnInit="dsShelves_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
