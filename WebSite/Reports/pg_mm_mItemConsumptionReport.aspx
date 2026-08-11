<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_mItemConsumptionReport.aspx.cs"
    Inherits="DentaSoft.Reports.pg_mm_mItemConsumptionReport" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            border-radius: 4px;
            text-shadow: 0 1px 1px rgba(0, 0, 0, 0.2);
        }

        .button-success {
            background: rgb(28, 184, 65); /* this is a green */
        }

        .MyGridClass .rgDataDiv {
            height: auto !important;
        }
    </style>
    <style type="text/css">
        .styled-button {
            background-color: #606c88;
            color: #fff;
            font-family: 'Helvetica Neue',sans-serif;
            font-size: 12px;
            line-height: 30px;
            border-radius: 20px;
            -webkit-border-radius: 20px;
            -moz-border-radius: 20px;
            border: 0;
            text-shadow: #C17C3A 0 -1px 0;
            width: 100px;
            height: 32px;
        }

        .ShowCleander {
            z-index: 9999;
        }
    </style>
    <%--rgDataDiv--%>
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


            function requestStart(sender, args) {
                if (args.get_eventTarget().indexOf("DownloadPDF") > 0)
                    args.set_enableAjax(false);
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_LinkReport(varItem, varItemID, varFromDate, varToDate, OUID, varFlag) {
                var oWnd = radopen("../Reports/pg_mm_mItemReport_Link.aspx?Item=" + varItem + "&ItemID=" + varItemID + "&From=" + varFromDate + "&To=" + varToDate + "&OUID=" + OUID + "&Flag=" + varFlag, "RadWindow1");
                oWnd.Center();
            }

            function Open_Stock_DetailPage(TransactionNo) {
                //debugger
                alert(TransactionNo);
                var oWnd = radopen("../Report/pg_mm_StockDetails.aspx?TransactionNo=" + TransactionNo, "RadWindow1");
                oWnd.Center();
            }

        </script>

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
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdItemStock">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdItemConsumption">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemConsumption" UpdatePanelRenderMode="Inline" />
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
                <%--  <telerik:AjaxSetting AjaxControlID="imgbtnItem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItem" UpdatePanelRenderMode="Inline" />
                    
                    
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtItemCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="imgbtnItemCategory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemCategoryID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategoryCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemCategory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtItemTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="imgbtnItemType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemTypeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemTypeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtItemGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdStockDetails">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl ControlID="grdStockDetails" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="imgbtnItemGroup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfItemGroupID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroupCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtItemGroup" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdItemInformation" UpdatePanelRenderMode="Inline" />
                    
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="cmbTransitionType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfTransitionTypeID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdItemConsumptionStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnPrint" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTransactionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnNewPrint" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNewPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnNewPrint" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTransactionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnPrint" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnPrint" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnNewPrint" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlItemStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmplyeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSupppler">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSupplierDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSupplierID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbTransactionType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnPrint" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnNewPrint" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTransactionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionNo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                
                <telerik:AjaxSetting AjaxControlID="grdItemConsumptionStock">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemConsumptionStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnPrint" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpStockDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnNewPrint" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpStockDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpStockDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdStockDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="lnkbtnTransactionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpStockDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnTransactionNo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lblViewHistory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpStockDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblViewHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbStockStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbStockStatus" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td align="left">
                    <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Logistic_Combo_Without_Width"
                        Width="180PX">
                    </telerik:RadComboBox>
                </td>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ITEM INWARD/OUTWARD REPORT" SkinID="ScreenInformation"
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
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="lblItem" runat="server" Text="Item"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemCode" TabIndex="1" AutoCompleteType="Disabled"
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
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemTypeCode" TabIndex="2"
                            AutoPostBack="true" OnTextChanged="txtItemTypeCode_TextChanged" AutoCompleteType="Disabled"
                            runat="server">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnItemType" runat="server" OnClick="imgbtnItemType_Click"
                            ImageUrl="../Image/Component_Search.png" />
                        <asp:HiddenField ID="hdfItemTypeID" runat="server" />
                    </td>
                    <td>
                        <asp:Label ID="lbl" runat="server" Text="Transfer to" Visible="false"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtItemType" runat="server" SkinID="Logistic_Text_ReadOnly" Visible="false"
                            TabIndex="-1">
                        </telerik:RadTextBox>

                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" Width="150px" ID="cmbOU" runat="server"
                            TabIndex="2" Visible="false">
                        </telerik:RadComboBox>

                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblItemGroup" runat="server" Text="Item group"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtItemGroupCode" TabIndex="3"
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
                        <asp:Label ID="lblDeliveryBoyEMP" runat="server" Text="Employee"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtEmployeeCode" runat="server"
                            OnTextChanged="txtEmployeeCode_TextChanged" AutoPostBack="true" TabIndex="4"
                            AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnDeliveryBoyEMP" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnDeliveryBoyEMP_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfEmplyeeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>

                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtCustomerCode" runat="server" AutoPostBack="true"
                            OnTextChanged="txtCustomerCode_TextChanged" TabIndex="5">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgCustomerCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgCustomerCode_Click" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtCustomerDescription" runat="server" TabIndex="-1" SkinID="Logistic_Text_ReadOnly">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfCustomerID" runat="server" />
                    </td>
                    <td>
                        <asp:Label ID="lblSupplierCode" runat="server" Text="Supplier"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtSupplierCode" runat="server" AutoPostBack="true"
                            OnTextChanged="txtSupplierCode_TextChanged" TabIndex="6">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgSupplierCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgSupplierCode_Click" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtSupplierDescription" runat="server" TabIndex="-1" SkinID="Logistic_Text_ReadOnly">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfsupplierID" runat="server" />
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
                    <td>
                        <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbStatus" runat="server">
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Barcode No."></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtBarcodeNo" runat="server" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblOwnName" runat="server" Text="Own Name"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtOwnName" runat="server" AutoCompleteType="Disabled"
                            TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblTransNo" runat="server" Text="Transaction No."></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtTransactionNo" runat="server" AutoCompleteType="Disabled"
                            TabIndex="-1" Enabled="false">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblStockStatus" runat="server" Text="Stock Status"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Logistic_Combo_Without_Width" ID="cmbStockStatus" runat="server">
                            <Items>
                                <%--<telerik:RadComboBoxItem Value="-1" Text="" />--%>
                                <telerik:RadComboBoxItem Value="0" Text="All" />
                                <telerik:RadComboBoxItem Value="1" Text="Open" />                                
                                <telerik:RadComboBoxItem Value="2" Text="Partially Completed" />
                                <telerik:RadComboBoxItem Value="3" Text="Completed" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:CheckBox ID="chkT1" runat="server" Text="T-1" Checked="true"/>
                    </td>
                    <td align="right" colspan="2">
                        <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_LightBlue" Text="Get Detail"
                            TabIndex="10" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                    </td>
                    <td>
                        <asp:Button ID="lnkbtnPrint" runat="server" Text="Print Barcode" OnClick="lnkbtnPrint_Click"
                            TabIndex="2" CssClass="btn_LightBlue" Visible="false" />

                         <asp:Button ID="lnkbtnNewPrint" runat="server" Text="Print New Barcode" OnClick="lnkbtnNewPrint_Click"
                            TabIndex="2" CssClass="btn_LightBlue" Visible="false" />

                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <%--<h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="ITEM CONSUMPTION REPORT" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>  OnItemDataBound="grdItemConsumption_ItemDataBound" --%>
                <div class="Control_Holder">
                    <br />
                    <telerik:RadGrid ID="grdItemConsumption" runat="server" OnPreRender="grdItemConsumption_PreRender" HeaderStyle-Width="150px"
                        Skin="Simple" AllowMultiRowEdit="true" Height="455px" AutoGenerateColumns="true" OnColumnCreated="grdItemConsumption_ColumnCreated"
                        OnNeedDataSource="grdItemConsumption_NeedDataSource" TabIndex="-1" GridLines="Both" OnItemCommand="grdItemConsumption_ItemCommand"
                        SkinID="Logistic_Grid_StockReport_AutoColumns" ShowFooter="true" FooterStyle-Font-Bold="true"
                        AllowPaging="true" PageSize="13" OnPageIndexChanged="grdItemConsumption_PageIndexChanged"
                        ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true" ExportSettings-FileName="InwardOutward"
                        ExportSettings-IgnorePaging="true"
                        OnItemCreated="grdItemConsumption_ItemCreated">
                        <ExportSettings>
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                    runat="server" />
                            </CommandItemTemplate>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="true" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                        <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                    </telerik:RadGrid>

                    <telerik:RadGrid ID="grdItemConsumptionStock" runat="server"
                        Height="400px" AutoGenerateColumns="false" SkinID="Logistic_Grid_Without_Height"
                        ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" GridLines="Both" ShowFooter="true"
                        TabIndex="-1">
                        <MasterTableView Width="100%">

                            <Columns>
                                <telerik:GridBoundColumn DataField="TransactionDate" UniqueName="TransactionDate"
                                    HeaderText="Transaction Date" HeaderStyle-Width="10px" ItemStyle-HorizontalAlign="Center"
                                    DataType="System.String">
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn UniqueName="TransactionNumber" HeaderText="Transaction number" HeaderStyle-Width="10px"
                                    SortExpression="TransactionNumber" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnTransactionNo" runat="server" Text='<%# Eval("TransactionNumber")%>'
                                            ForeColor="Blue" OnClick="lnkbtnTransactionNo_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="Trans" UniqueName="Trans"
                                    HeaderText="Transaction Date" HeaderStyle-Width="0px" Visible="false"
                                    DataType="System.String">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="CompletedCode" UniqueName="CompletedCode"
                                    HeaderText="Completed Code" HeaderStyle-Width="10px" Visible="true" ItemStyle-HorizontalAlign="Center"
                                    DataType="System.String">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="PendingCode" UniqueName="PendingCode" ItemStyle-HorizontalAlign="Center"
                                    HeaderText="Pending Code" HeaderStyle-Width="10px" Visible="true"
                                    DataType="System.String">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="OutofStock" UniqueName="OutofStock"
                                    HeaderText="Out of Stock" HeaderStyle-Width="10px" Visible="true" ItemStyle-HorizontalAlign="Center"
                                    DataType="System.String">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="RequestedCode" UniqueName="RequestedCode"
                                    HeaderText="No of Code" HeaderStyle-Width="10px" Visible="true" ItemStyle-HorizontalAlign="Center"
                                    DataType="System.String">
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn UniqueName="TransactionNumber" HeaderText="View History" HeaderStyle-Width="20px"
                            SortExpression="TransactionNumber" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lblViewHistory" runat="server" Text='View History'
                                    ForeColor="Blue" OnClick="lblViewHistory_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                                
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>


                    <telerik:RadToolTip ID="tltpStockDetails" Position="TopCenter" Animation="Slide" runat="server"
                        IsClientID="true" ManualClose="true" Skin="Web20" Width="1200px" Height="500px"
                        BackColor="Gold" ShowEvent="FromCode" ContentScrolling="Auto">
                        <div class="Control_Holder">
                            <asp:Panel ID="pnlAddRemark" runat="server" style="text-align:center">
                                <div style="border: 2px solid #a1a1a1; padding: 10px 40px; background-color: cornsilk; font-weight: bold; border-radius: 25px; margin-left: 40px; margin-right: 40px; width: 1000px; margin-top: 5px;">
                                    <table>
                                        <tr align="center">
                                            <asp:Label ID="tltpAddRemrk" runat="server" Text="AddRemrk" Style="font-family: revert; font-size: 15px; font-weight: 500; color: blue; text-align:center"></asp:Label>
                                        </tr>
                                    </table>
                                </div>
                                <br />
                                <%--SkinID="Logistic_Grid_Without_Height"--%>
                                <telerik:RadGrid ID="grdStockDetails" runat="server" SkinID="Logistic_Grid_Without_Height"
                                    OnPreRender="grdStockDetails_PreRender" OnNeedDataSource="grdStockDetails_NeedDataSource"
                                    OnItemCreated="grdStockDetails_ItemCreated" OnItemCommand="grdStockDetails_ItemCommand" OnItemDataBound="grdStockDetails_ItemDataBound"
                                    Height="350px" ClientSettings-Scrolling-ScrollHeight="100px" CssClass="MyGridClass">
                                    <MasterTableView TableLayout="Auto" Width="100%">
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                                InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" Visible="false">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No."
                                                HeaderStyle-Width="30px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                HeaderStyle-Font-Italic="true" DataType="System.Int16" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode"
                                                HeaderText="Item Code" HeaderStyle-Width="40px"
                                                DataType="System.String" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ItemDescription" UniqueName="ItemDescription"
                                                HeaderText="Item Description" HeaderStyle-Width="200px" ReadOnly="true"
                                                DataType="System.String">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="RequestedQuantity" UniqueName="RequestedQuantity"
                                                HeaderText="Requested Quantity" HeaderStyle-Width="40px" ReadOnly="true"
                                                DataType="System.Int16">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="TransferedQuantity" UniqueName="TransferedQuantity"
                                                HeaderText="Transferred Quantity" HeaderStyle-Width="40px" ReadOnly="true"
                                                DataType="System.Int16">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="PendingInStockQuantity" UniqueName="PendingInStockQuantity"
                                                HeaderText="Pending In Stock Quantity" HeaderStyle-Width="40px"
                                                DataType="System.String" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="PendingOutOfStockQuantity" UniqueName="PendingOutOfStockQuantity"
                                                HeaderText="Pending Out Of Stock Quantity" HeaderStyle-Width="40px"
                                                DataType="System.String" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="StockTransferRequestID" UniqueName="StockTransferRequestID"
                                                HeaderText="Stock Transfer Id" HeaderStyle-Width="100px" Visible="false"
                                                DataType="System.Int16" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="StockTransferRequestDetailID" UniqueName="StockTransferRequestDetailID"
                                                HeaderText="Stock Transfer Detail Id" HeaderStyle-Width="100px" Visible="false" ReadOnly="true"
                                                DataType="System.Int16">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ReferenceID" UniqueName="ReferenceID"
                                                HeaderText="Stock Transfer Detail Reference Id" HeaderStyle-Width="100px" Visible="false"
                                                DataType="System.Int16" ReadOnly="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ChangeQuantity" UniqueName="ChangeQuantity"
                                                HeaderText="Change Quantity" HeaderStyle-Width="40px"
                                                DataType="System.Decimal">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="RequestedUnit" UniqueName="RequestedUnit"
                                                HeaderText="Requested Quantity" HeaderStyle-Width="40px"
                                                DataType="System.Decimal">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ChangeUnits" UniqueName="ChangeUnits"
                                                HeaderText="Changed Quantity" HeaderStyle-Width="40px"
                                                DataType="System.Decimal">
                                            </telerik:GridBoundColumn>
                                             <telerik:GridBoundColumn DataField="MUser" UniqueName="MUser"
                                                HeaderText="Created By" HeaderStyle-Width="80px"
                                                DataType="System.string">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"
                                                HeaderText="Creation Date" HeaderStyle-Width="80px"
                                                DataType="System.string">
                                            </telerik:GridBoundColumn>                                           
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </asp:Panel>
                        </div><br />
                        <asp:Button ID="btnSave" runat="server" CssClass="btn_LightBlue" Text="Save"
                            TabIndex="10" ValidationGroup="SavingValidationGetDetail" OnClick="btnSave_Click" />
                    </telerik:RadToolTip>

                </div>
            </div>
        </asp:Panel>


        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" CommandName="Print" TabIndex="11"
                            Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="12" Visible="true" OnClick="btnClear_Click   " />
                    </asp:Panel>
                </td>
            </tr>
        </table>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" />

        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent"
            Style="display: none;" />
    </form>
</body>
</html>
