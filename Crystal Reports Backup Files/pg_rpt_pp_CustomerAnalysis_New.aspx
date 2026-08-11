<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_CustomerAnalysis_New.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_CustomerAnalysis_New" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            font-size: smaller;
        }

        .button-success {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: smaller;
        }
    </style>
    <style type="text/css">
       
    </style>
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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) ||
                     (eventArgs.EventTarget.indexOf("btnPrint") != -1) || (eventArgs.EventTarget.indexOf("gridBtnExcel2") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_CustomerAnalysis_New_Attempts(varTypeOfReportID, varHeaderTypeID, varCustomerCode, varMonth, varYear, varHeaderName) {
                var oWnd = radopen("../Reports/pg_rpt_pp_CustomerAnalysis_New_Attempts.aspx?TypeOfReportID=" + varTypeOfReportID + "&HeaderTypeID=" + varHeaderTypeID + "&CustomerCode=" + varCustomerCode + "&Month=" + varMonth + "&Year=" + varYear + "&HeaderName=" + varHeaderName, "RadWindow1");
                oWnd.Center();
            }
        </script>

    </telerik:RadScriptBlock>
    <script type="text/javascript">

        function CheckAll() {
            $(document).ready(function () {
                $('#cmbSubHeader_i0_chkSelectHeader').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbSubHeader_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbSubHeader_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbArea_i0_chkSelectArea').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbArea_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbArea_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbMonth_i0_chkSelectMonth').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbMonth_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbMonth_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbOU_i0_chkOU').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbOU_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbOU_DropDown input').removeAttr("checked");
                    }
                });
            });
        }

    </script>
</head>
<body>
    <form id="frmCustomerAnalysis" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReportType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOU" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="AbbreviationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbWeek" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbVariation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCriteria" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbTeritory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbHeader">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbOU" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="AbbreviationID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdPriceList">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPriceList" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnFromCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDiscription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDiscription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTeritory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbArea" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdUnits_Product">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUnits_Product" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdUnits_ProductCategory">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUnits_ProductCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdUnits_ProductGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUnits_ProductGroup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdTurnOver">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdTurnOver" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdUnitsConsolidated">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUnitsConsolidated" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdUnitsConsolidatedNew">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUnitsConsolidatedNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpPCategoryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdPCategoryDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUnitsConsolidatedNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPCategoryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbWeek">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbVariation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCriteria" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbVariation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPercentage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCriteria" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER ANALYSIS" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlCustomerAnalysis" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblReportType" runat="server" Text="Type of Report"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbReportType" runat="server" TabIndex="1"
                                    OnSelectedIndexChanged="cmbReportType_SelectedIndexChanged" AutoPostBack="true" DropDownWidth="220px"
                                    HighlightTemplatedItems="true">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" />
                                        <telerik:RadComboBoxItem Value="1" Text="Price List" />
                                        <telerik:RadComboBoxItem Value="2" Text="Units" />
                                        <telerik:RadComboBoxItem Value="3" Text="Turnover" />
                                        <telerik:RadComboBoxItem Value="4" Text="Consolidated (Units and Turnover)" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Withoutwidth" Width="130px" ID="txtCustomerCode"
                                    OnTextChanged="txtCustomerCode_TextChanged" runat="server" TabIndex="2" AutoPostBack="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnFromCustomerCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imbbtnFromCustomer_Click" TabIndex="3" />
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDiscription" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    Width="255px" ReadOnly="true" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTeritory" runat="server" Text="Sales Territory"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbTeritory" runat="server" TabIndex="4"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbTeritory_SelectedIndexChanged"
                                    HighlightTemplatedItems="true">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblArea" runat="server" Text="Sales Area"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbArea" runat="server" TabIndex="5"
                                    HighlightTemplatedItems="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSelectArea" runat="server" AutoPostBack="false" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblMonth" runat="server" Text="Month"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbMonth" runat="server" TabIndex="6"
                                    HighlightTemplatedItems="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSelectMonth" runat="server" AutoPostBack="false" Text='<%# Eval("Name")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("Name")%>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Month")%>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblYear" runat="server" Text='<%# Eval("Year")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblHeaderType" runat="server" Text="Header Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbHeader" runat="server" TabIndex="7"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbHeader_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" />
                                        <telerik:RadComboBoxItem Value="1" Text="Product" />
                                        <telerik:RadComboBoxItem Value="2" Text="Product Group" Visible="false" />
                                        <telerik:RadComboBoxItem Value="3" Text="Product Category" Visible="false" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCommon" runat="server" Text="Select"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" DropDownWidth="290px" ID="cmbSubHeader"
                                    runat="server" TabIndex="8" HighlightTemplatedItems="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSelectHeader" runat="server" Text='<%# Eval("Description")%>'
                                                        AutoPostBack="false" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblID" runat="server" Text='<%# Eval("ID")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                                <telerik:RadComboBox SkinID="Pages_Combo" DropDownWidth="290px" ID="cmbProduct" Visible="false"
                                    runat="server" TabIndex="9" HighlightTemplatedItems="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSelectHeader" runat="server" Text='<%# Eval("Description")%>'
                                                        AutoPostBack="false" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="true"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                                <telerik:RadComboBox SkinID="Pages_Combo" DropDownWidth="290px" ID="cmbProductGroup"
                                    Visible="false" runat="server" TabIndex="10" HighlightTemplatedItems="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSelectHeader" runat="server" Text='<%# Eval("Description")%>'
                                                        AutoPostBack="false" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="true"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                                <telerik:RadComboBox SkinID="Pages_Combo" DropDownWidth="290px" ID="cmbProductCategory"
                                    Visible="false" runat="server" TabIndex="11" HighlightTemplatedItems="true">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkSelectHeader" runat="server" Text='<%# Eval("Description")%>'
                                                        AutoPostBack="false" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="true"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblOU" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox ID="cmbOU" runat="server" SkinID="Pages_Combo" DropDownWidth="200px" TabIndex="12">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkOU" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblWeek" runat="server" Text="Week"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbWeek" runat="server" TabIndex="13"
                                    OnSelectedIndexChanged="cmbWeek_SelectedIndexChanged" AutoPostBack="true">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="All" Selected="true" />
                                        <telerik:RadComboBoxItem Value="1" Text="Week 1" />
                                        <telerik:RadComboBoxItem Value="2" Text="Week 2" />
                                        <telerik:RadComboBoxItem Value="3" Text="Week 3" />
                                        <telerik:RadComboBoxItem Value="4" Text="Week 4" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblVariation" runat="server" Text="Variation"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbVariation" runat="server" TabIndex="14"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbVariation_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" Selected="true" />
                                        <telerik:RadComboBoxItem Value="1" Text="Growth" />
                                        <telerik:RadComboBoxItem Value="2" Text="Fall" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPercentage" runat="server" Text="Percentage"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox SkinID="Pages_Text_Withoutwidth" ID="txtPercentage" runat="server" Type="Percent"
                                    TabIndex="15" AutoPostBack="false" MinValue="0.1" MaxValue="100" Width="135px">
                                </telerik:RadNumericTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCriteria" runat="server" Text="Criteria"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCriteria" runat="server" TabIndex="16">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="" Selected="true" />
                                        <telerik:RadComboBoxItem Value="1" Text=">" />
                                        <telerik:RadComboBoxItem Value="2" Text="<" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="7" align="right">
                                <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="17" OnClick="btnGetDetail_Click" />
                            </td>
                            <td align="center">&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                <asp:Button ID="btnPrint" runat="server" Visible="true" Text="Export" CssClass="btn_Red"
                                    OnClick="btnPrint_Click" Width="45px" TabIndex="18" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlDetail" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1_1"></td>
                    <td class="TD1_2"></td>
                    <td class="TD1_3"></td>
                    <td class="TD1_4"></td>
                    <td class="TD1_5"></td>
                    <td class="TD1_6"></td>
                </tr>
                <tr id="trOld" runat="server">
                    <td colspan="6">
                        <telerik:RadGrid ID="grdPriceList" runat="server" OnPreRender="grdPriceList_PreRender"
                            AllowMultiRowEdit="true" OnNeedDataSource="grdPriceList_NeedDataSource"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" AutoGenerateColumns="true" OnItemDataBound="grdPriceList_ItemDataBound"
                            AllowSorting="true" OnSortCommand="grdPriceList_SortCommand" AllowPaging="true"
                            PageSize="50" OnPageIndexChanged="grdPriceList_PageIndexChanged" OnItemCommand="grdPriceList_ItemCommand"
                            ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true" ShowFooter="false">
                        </telerik:RadGrid>
                        <telerik:RadGrid ID="grdUnits_Product" runat="server" OnPreRender="grdUnits_Product_PreRender" HeaderStyle-Width="100px"
                            Skin="Simple" AllowMultiRowEdit="false" GridLines="Both" OnNeedDataSource="grdUnits_Product_NeedDataSource"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="true"
                            OnItemDataBound="grdUnits_Product_ItemDataBound" AllowSorting="true" OnSortCommand="grdUnits_Product_SortCommand"
                            OnItemCommand="grdUnits_Product_ItemCommand" AllowPaging="true" PageSize="50" Height="450px"
                            OnPageIndexChanged="grdUnits_Product_PageIndexChanged" ShowFooter="false" ExportSettings-ExportOnlyData="true"
                            ExportSettings-IgnorePaging="true" OnCustomAggregate="grdUnits_Product_CustomAggregate"
                            SkinID="Pages_Grid_Without_Height_Export" OnItemCreated="grdUnits_Product_ItemCreated">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%" GroupsDefaultExpanded="true"
                                GroupLoadMode="Client" ShowGroupFooter="true">
                                <GroupByExpressions>
                                    <telerik:GridGroupByExpression>
                                        <SelectFields>
                                            <telerik:GridGroupByField FieldName="Customer" HeaderText="Customer" HeaderValueSeparator=" : "
                                                FormatString="<strong>{0}</strong>" />
                                        </SelectFields>
                                        <GroupByFields>
                                            <telerik:GridGroupByField FieldName="Customer" SortOrder="Ascending" />
                                        </GroupByFields>
                                    </telerik:GridGroupByExpression>
                                </GroupByExpressions>
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" Visible="false" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Attempt" HeaderStyle-Width="65px" HeaderText="Follow UP"
                                        DataField="Attempt" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAttempt" runat="server"></asp:Label>
                                            <asp:LinkButton ID="lnkbtnviewAttempt" runat="server" Text="..."
                                                OnClick="lnkbtnviewAttempt_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="LastFollowUpDate" UniqueName="LastFollowUpDate" HeaderText="Last Follow Up Date"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="155px"  DataFormatString="{0:dd-MM-yyyy}" 
                                        DataType="System.String" ReadOnly="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="true" />
                        </telerik:RadGrid>
                        <telerik:RadGrid ID="grdUnits_ProductGroup" runat="server" OnPreRender="grdUnits_ProductGroup_PreRender"
                            Skin="Simple" AllowMultiRowEdit="false" GridLines="Both" OnNeedDataSource="grdUnits_ProductGroup_NeedDataSource"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="false"
                            OnItemDataBound="grdUnits_ProductGroup_ItemDataBound" AllowSorting="true" OnSortCommand="grdUnits_ProductGroup_SortCommand"
                            OnItemCommand="grdUnits_ProductGroup_ItemCommand" AllowPaging="true" PageSize="50"
                            OnPageIndexChanged="grdUnits_ProductGroup_PageIndexChanged" ShowFooter="false"
                            ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true" OnCustomAggregate="grdUnits_ProductGroup_CustomAggregate"
                            SkinID="Pages_Grid_Without_Height_Export" OnItemCreated="grdUnits_ProductGroup_ItemCreated">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%" GroupsDefaultExpanded="true"
                                GroupLoadMode="Client" ShowGroupFooter="true">
                                <GroupByExpressions>
                                    <telerik:GridGroupByExpression>
                                        <SelectFields>
                                            <telerik:GridGroupByField FieldName="Customer" HeaderText="Customer" HeaderValueSeparator=" : "
                                                FormatString="<strong>{0}</strong>" />
                                        </SelectFields>
                                        <GroupByFields>
                                            <telerik:GridGroupByField FieldName="Customer" />
                                        </GroupByFields>
                                    </telerik:GridGroupByExpression>
                                </GroupByExpressions>
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <%--       <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Attempt" HeaderStyle-Width="65px" HeaderText="Follow UP"
                                        DataField="Attempt" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAttempt" runat="server"></asp:Label>
                                             <asp:LinkButton ID="lnkbtnviewAttempt" runat="server" Text="..."
                                                OnClick="lnkbtnviewAttempt_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>--%>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="true" />
                        </telerik:RadGrid>
                        <telerik:RadGrid ID="grdUnits_ProductCategory" runat="server" OnPreRender="grdUnits_ProductCategory_PreRender"
                            Skin="Simple" AllowMultiRowEdit="false" GridLines="Both" OnNeedDataSource="grdUnits_ProductCategory_NeedDataSource"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="false"
                            OnItemDataBound="grdUnits_ProductCategory_ItemDataBound" AllowSorting="true"
                            OnSortCommand="grdUnits_ProductCategory_SortCommand" OnItemCommand="grdUnits_ProductCategory_ItemCommand"
                            AllowPaging="true" PageSize="50" OnPageIndexChanged="grdUnits_ProductCategory_PageIndexChanged"
                            ShowFooter="false" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true"
                            OnCustomAggregate="grdUnits_ProductCategory_CustomAggregate" SkinID="Pages_Grid_Without_Height_Export"
                            OnItemCreated="grdUnits_ProductCategory_ItemCreated">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%" GroupsDefaultExpanded="true"
                                GroupLoadMode="Client" ShowGroupFooter="true">
                                <GroupByExpressions>
                                    <telerik:GridGroupByExpression>
                                        <SelectFields>
                                            <telerik:GridGroupByField FieldName="Customer" HeaderText="Customer" HeaderValueSeparator=" : "
                                                FormatString="<strong>{0}</strong>" />
                                        </SelectFields>
                                        <GroupByFields>
                                            <telerik:GridGroupByField FieldName="Customer" />
                                        </GroupByFields>
                                    </telerik:GridGroupByExpression>
                                </GroupByExpressions>
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <%--    <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Attempt" HeaderStyle-Width="65px" HeaderText="Follow UP"
                                        DataField="Attempt" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAttempt" runat="server"></asp:Label>
                                             <asp:LinkButton ID="lnkbtnviewAttempt" runat="server" Text="..."
                                                OnClick="lnkbtnviewAttempt_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>--%>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="true" />
                        </telerik:RadGrid>
                        <telerik:RadGrid ID="grdTurnOver" runat="server" OnPreRender="grdTurnOver_PreRender" Width="100%"
                            SkinID="Pages_Grid_Without_Height_Export" AllowMultiRowEdit="true" OnNeedDataSource="grdTurnOver_NeedDataSource"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" AutoGenerateColumns="false" OnItemDataBound="grdTurnOver_ItemDataBound"
                            AllowSorting="true" OnSortCommand="grdTurnOver_SortCommand" AllowPaging="true" ClientSettings-AllowColumnsReorder="true"
                            PageSize="50" OnPageIndexChanged="grdTurnOver_PageIndexChanged" OnItemCommand="grdTurnOver_ItemCommand"
                            ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true" ShowFooter="true" Height="450px"
                            OnCustomAggregate="grdTurnOver_CustomAggregate" OnItemCreated="grdTurnOver_ItemCreated">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%" GroupsDefaultExpanded="true"
                                GroupLoadMode="Client" ShowGroupFooter="false">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" Visible="false" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Attempt" HeaderStyle-Width="65px" HeaderText="Follow UP"
                                        DataField="Attempt" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAttempt" runat="server"></asp:Label>
                                            <asp:LinkButton ID="lnkbtnviewAttempt" runat="server" Text="..."
                                                OnClick="lnkbtnviewAttempt_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn DataField="LastFollowUpDate" UniqueName="LastFollowUpDate" HeaderText="Last Follow Up Date"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="155px"  DataFormatString="{0:dd-MM-yyyy}" 
                                        DataType="System.String" ReadOnly="true" />

                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code"
                                        HeaderStyle-Width="60px" ReadOnly="true" Visible="true"
                                        DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                        HeaderStyle-Width="160px" ReadOnly="true" Visible="true"
                                        DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="Ageing" Visible="true" UniqueName="Ageing" HeaderText="Ageing"
                                        HeaderStyle-Width="170px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" SortExpression="Ageing">
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="OUID" UniqueName="OUID" HeaderText="OUID" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Visible="false" />

                                    <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="OU" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="Jan" UniqueName="Jan" HeaderText="Jan"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Feb" UniqueName="Feb" HeaderText="Feb"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Mar" UniqueName="Mar" HeaderText="Mar"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Apr" UniqueName="Apr" HeaderText="Apr"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="May" UniqueName="May" HeaderText="May"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Jun" UniqueName="Jun" HeaderText="Jun"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Jul" UniqueName="Jul" HeaderText="Jul"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Aug" UniqueName="Aug" HeaderText="Aug"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Sep" UniqueName="Sep" HeaderText="Sep"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Oct" UniqueName="Oct" HeaderText="Oct"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Nov" UniqueName="Nov" HeaderText="Nov"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Dec" UniqueName="Dec" HeaderText="Dec"
                                        HeaderStyle-Width="75px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Week1" UniqueName="Week1" HeaderText="Week 1"
                                        HeaderStyle-Width="55px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridTemplateColumn UniqueName="Variance1" HeaderStyle-Width="110px" HeaderText="Var1 %"
                                        HeaderStyle-VerticalAlign="Middle" ItemStyle-VerticalAlign="Middle" Reorderable="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVariance1" runat="server" Text='<%# Eval("Variance1", "{0:n}")%>'></asp:Label>
                                            <asp:Image ID="ImgVariance1" runat="server" ImageUrl="" ImageAlign="Right" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn DataField="Week2" UniqueName="Week2" HeaderText="Week 2"
                                        HeaderStyle-Width="55px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridTemplateColumn UniqueName="Variance2" HeaderStyle-Width="110px" HeaderText="Var2 %"
                                        HeaderStyle-VerticalAlign="Middle" ItemStyle-VerticalAlign="Middle" Reorderable="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVariance2" runat="server" Text='<%# Eval("Variance2", "{0:n}")%>'></asp:Label>
                                            <asp:Image ID="ImgVariance2" runat="server" ImageUrl="" ImageAlign="Right" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn DataField="Week3" UniqueName="Week3" HeaderText="Week 3"
                                        HeaderStyle-Width="55px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridTemplateColumn UniqueName="Variance3" HeaderStyle-Width="110px" HeaderText="Var3 %"
                                        HeaderStyle-VerticalAlign="Middle" ItemStyle-VerticalAlign="Middle" Reorderable="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVariance3" runat="server" Text='<%# Eval("Variance3", "{0:n}")%>'></asp:Label>
                                            <asp:Image ID="ImgVariance3" runat="server" ImageUrl="" ImageAlign="Right" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn DataField="Week4" UniqueName="Week4" HeaderText="Week 4"
                                        HeaderStyle-Width="55px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridTemplateColumn UniqueName="Variance4" HeaderStyle-Width="110px" HeaderText="Var4 %"
                                        HeaderStyle-VerticalAlign="Middle" ItemStyle-VerticalAlign="Middle" Reorderable="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVariance4" runat="server" Text='<%# Eval("Variance4", "{0:n}")%>'></asp:Label>
                                            <asp:Image ID="ImgVariance4" runat="server" ImageUrl="" ImageAlign="Right" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn DataField="MonthTotal" UniqueName="MonthTotal" HeaderText="Month Total"
                                        HeaderStyle-Width="80px" ReadOnly="true" Visible="true"
                                        DataType="System.Decimal" />

                                    <telerik:GridTemplateColumn UniqueName="ThisMonthVariation" HeaderStyle-Width="110px" HeaderText="Month Variation"
                                        HeaderStyle-VerticalAlign="Middle" ItemStyle-VerticalAlign="Middle" Reorderable="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblThisMonthVariation" runat="server" Text='<%# Eval("ThisMonthVariation", "{0:n}")%>'></asp:Label>
                                            <asp:Image ID="ImgThisMonthVariation" runat="server" ImageUrl="" ImageAlign="Right" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn DataField="Total" UniqueName="Total" HeaderText="Grand Total"
                                        HeaderStyle-Width="80px" ReadOnly="true" Visible="true" DataFormatString="{0:f2}"
                                        DataType="System.Decimal" />

                                    <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                        HeaderStyle-Width="50px" ReadOnly="true" Visible="true"
                                        DataType="System.String" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="false" />
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr id="trNew" runat="server" visible="false">
                    <td colspan="6">
                        <telerik:RadGrid ID="grdUnitsConsolidated" runat="server" OnColumnCreating="grdUnitsConsolidated_ColumnCreating"
                            OnPageIndexChanged="grdUnitsConsolidated_PageIndexChanged" OnNeedDataSource="grdUnitsConsolidated_NeedDataSource"
                            Skin="Simple" AllowMultiRowEdit="false" GridLines="Both"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="true" HeaderStyle-Width="100px"
                            AllowSorting="false" Height="450px"
                            AllowPaging="true" PageSize="50"
                            ShowFooter="true" ExportSettings-ExportOnlyData="true"
                            ExportSettings-IgnorePaging="true"
                            SkinID="Pages_Grid_Without_Height_Export" OnItemCreated="grdUnitsConsolidated_ItemCreated">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true"
                                GroupLoadMode="Client" ShowGroupFooter="true">
                                <GroupByExpressions>
                                    <telerik:GridGroupByExpression>
                                        <SelectFields>
                                            <telerik:GridGroupByField FieldName="Customer" HeaderText="Customer" HeaderValueSeparator=" : "
                                                FormatString="<strong>{0}</strong>" />

                                        </SelectFields>
                                        <GroupByFields>
                                            <telerik:GridGroupByField FieldName="Customer" SortOrder="Ascending" />

                                        </GroupByFields>
                                    </telerik:GridGroupByExpression>
                                </GroupByExpressions>
                                <%-- <Columns>

                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code"  
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" 
                                        HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Month" UniqueName="Month" HeaderText="Month" FooterStyle-HorizontalAlign="Left"
                                        HeaderStyle-Width="25px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Redo%" UniqueName="Redo%" HeaderText="Redo %" FooterStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="35px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                    </telerik:GridBoundColumn>
                                     <telerik:GridBoundColumn DataField="TotalSale" UniqueName="TotalSale" HeaderText="Total Sale" FooterStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Aggregate="Sum" FooterText=" "  
                                        DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                    </telerik:GridBoundColumn>
                                      <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Total Units" FooterStyle-HorizontalAlign="Center"  
                                        HeaderStyle-Width="35px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Aggregate="Sum" FooterText=" "  
                                        DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                    </telerik:GridBoundColumn>
                                      <telerik:GridBoundColumn DataField="ProductPrice" UniqueName="ProductPrice" HeaderText="Product Price" FooterStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                    </telerik:GridBoundColumn>
                                       <telerik:GridBoundColumn DataField="ProductSale" UniqueName="ProductSale" HeaderText="Product Sale" FooterStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"   Aggregate="Sum" FooterText=" "     
                                        DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                    </telerik:GridBoundColumn>
                                         <telerik:GridBoundColumn DataField="ProductUnits" UniqueName="ProductUnits" HeaderText="Product Units" FooterStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"   Aggregate="Sum" FooterText=" "     
                                        DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                    </telerik:GridBoundColumn>
                                      <telerik:GridBoundColumn DataField="ProductRedo" UniqueName="ProductRedo" HeaderText="Product Redo %" FooterStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                    </telerik:GridBoundColumn>
                                </Columns>--%>
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" Visible="false" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Attempt" HeaderStyle-Width="65px" HeaderText="Follow UP"
                                        DataField="Attempt" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAttempt" runat="server"></asp:Label>
                                            <asp:LinkButton ID="lnkbtnviewAttempt" runat="server" Text="..."
                                                OnClick="lnkbtnviewAttempt_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="LastFollowUpDate" UniqueName="LastFollowUpDate" HeaderText="Last Follow Up Date"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="155px"  DataFormatString="{0:dd-MM-yyyy}" 
                                        DataType="System.String" ReadOnly="true" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="true" />
                        </telerik:RadGrid>

                        <%--Added by Neha--%>
                        <telerik:RadGrid ID="grdUnitsConsolidatedNew" runat="server" OnPreRender="grdUnitsConsolidatedNew_PreRender"
                            AllowMultiRowEdit="false" GridLines="Both" OnNeedDataSource="grdUnitsConsolidatedNew_NeedDataSource"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="false"
                            OnItemDataBound="grdUnitsConsolidatedNew_ItemDataBound" AllowSorting="true" Width="100%"
                            OnSortCommand="grdUnitsConsolidatedNew_SortCommand" OnItemCommand="grdUnitsConsolidatedNew_ItemCommand"
                            AllowPaging="true" PageSize="50" OnPageIndexChanged="grdUnitsConsolidatedNew_PageIndexChanged"
                            ShowFooter="true" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true"
                            OnCustomAggregate="grdUnitsConsolidatedNew_CustomAggregate" SkinID="Pages_Grid_Without_Height_Export"
                            OnItemCreated="grdUnitsConsolidatedNew_ItemCreated">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%" GroupsDefaultExpanded="true"
                                GroupLoadMode="Client" ShowGroupFooter="false">
                                <GroupByExpressions>
                                    <telerik:GridGroupByExpression>
                                        <SelectFields>
                                            <telerik:GridGroupByField FieldName="Customer" HeaderText="Customer" HeaderValueSeparator=" : "
                                                FormatString="<strong>{0}</strong>" />
                                        </SelectFields>
                                        <GroupByFields>
                                            <telerik:GridGroupByField FieldName="Customer" />
                                        </GroupByFields>
                                    </telerik:GridGroupByExpression>
                                </GroupByExpressions>
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" Visible="false" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="Attempt" HeaderStyle-Width="65px" HeaderText="Follow UP"
                                        DataField="Attempt" HeaderStyle-VerticalAlign="Bottom" ItemStyle-HorizontalAlign="Center"
                                        ItemStyle-VerticalAlign="Middle">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAttempt" runat="server"></asp:Label>
                                            <asp:LinkButton ID="lnkbtnviewAttempt" runat="server" Text="..."
                                                OnClick="lnkbtnviewAttempt_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn DataField="LastFollowUpDate" UniqueName="LastFollowUpDate" HeaderText="Last Follow Up Date"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="155px"  DataFormatString="{0:dd-MM-yyyy}" 
                                        DataType="System.String" ReadOnly="true" />

                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="80px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="CustomerID" UniqueName="CustomerID" HeaderText="CustomerID" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Visible="false" />

                                    <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="OUID" UniqueName="OUID" HeaderText="OUID" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Visible="false" />

                                    <telerik:GridBoundColumn DataField="OU" UniqueName="OU" HeaderText="OU" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="MonthSequence" UniqueName="MonthSequence" HeaderText="MonthSequence" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Visible="false" />

                                    <telerik:GridBoundColumn DataField="Month" UniqueName="Month" HeaderText="Month" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="Year" UniqueName="Year" HeaderText="Year" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" />

                                    <telerik:GridBoundColumn DataField="TotalSale" UniqueName="TotalSale" HeaderText="Amount" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Aggregate="Sum" FooterText=" " />

                                    <telerik:GridBoundColumn DataField="TotalUnits" UniqueName="TotalUnits" HeaderText="Units" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" Aggregate="Sum" FooterText=" " />

                                    <telerik:GridBoundColumn DataField="Redo" UniqueName="Redo" HeaderText="Redo%" DataFormatString="{0:n}" HeaderStyle-VerticalAlign="Bottom"
                                        HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" Aggregate="Avg" FooterText=" " />

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="Composite"
                                        UniqueName="Composite" Visible="false" HeaderStyle-Font-Underline="true" HeaderStyle-BorderStyle="Solid">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="Composite" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblCompositeCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblCompositeCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblCompositeCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnCompositeCS" runat="server" Text='<%# Eval("Composite_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnCompositeCU" runat="server" Text='<%# Eval("Composite_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <%--<td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnCompositeCR" runat="server" Text='<%# Eval("Composite_CR", "{0:n}") %>'
                                                            ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnCR_Click"></asp:LinkButton>
                                                    </td>--%>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="LinkButton1" runat="server" Text='<%# Eval("Composite_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblCompositeCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblCompositeCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblCompositeCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="E_Max"
                                        UniqueName="E_Max" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="E_Max" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblE_MaxCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblE_MaxCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblE_MaxCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnE_MaxCS" runat="server" Text='<%# Eval("E_Max_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnE_MaxCU" runat="server" Text='<%# Eval("E_Max_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnE_MaxCR" runat="server" Text='<%# Eval("E_Max_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblE_MaxCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblE_MaxCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblE_MaxCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="Full_Metal"
                                        UniqueName="Full_Metal" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="Full_Metal" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblFull_MetalCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblFull_MetalCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblFull_MetalCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnFull_MetalCS" runat="server" Text='<%# Eval("Full_Metal_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnFull_MetalCU" runat="server" Text='<%# Eval("Full_Metal_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnFull_MetalCR" runat="server" Text='<%# Eval("Full_Metal_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblFull_MetalCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblFull_MetalCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblFull_MetalCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="Implant"
                                        UniqueName="Implant" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="Implant" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblImplantCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblImplantCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblImplantCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnImplantCS" runat="server" Text='<%# Eval("Implant_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnImplantCU" runat="server" Text='<%# Eval("Implant_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnImplantCR" runat="server" Text='<%# Eval("Implant_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblImplantCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblImplantCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblImplantCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="INC"
                                        UniqueName="INC" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="INC" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblINCCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblINCCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblINCCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnINCCS" runat="server" Text='<%# Eval("INC_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnINCCU" runat="server" Text='<%# Eval("INC_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnINCCR" runat="server" Text='<%# Eval("INC_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblINCCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblINCCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblINCCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="MLS_PFM_NP"
                                        UniqueName="MLS_PFM_NP" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="MLS_PFM_NP" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblMLS_PFM_NPCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblMLS_PFM_NPCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblMLS_PFM_NPCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnMLS_PFM_NPCS" runat="server" Text='<%# Eval("MLS_PFM_NP_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnMLS_PFM_NPCU" runat="server" Text='<%# Eval("MLS_PFM_NP_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnMLS_PFM_NPCR" runat="server" Text='<%# Eval("MLS_PFM_NP_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblMLS_PFM_NPCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblMLS_PFM_NPCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblMLS_PFM_NPCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="Other"
                                        UniqueName="Other" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="Other" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblOtherCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblOtherCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblOtherCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnOtherCS" runat="server" Text='<%# Eval("Other_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnOtherCU" runat="server" Text='<%# Eval("Other_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnOtherCR" runat="server" Text='<%# Eval("Other_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblOtherCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblOtherCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblOtherCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="PFM_Captek"
                                        UniqueName="PFM_Captek" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="PFM_Captek" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_CaptekCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_CaptekCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_CaptekCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPFM_CaptekCS" runat="server" Text='<%# Eval("PFM_Captek_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPFM_CaptekCU" runat="server" Text='<%# Eval("PFM_Captek_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnPFM_CaptekCR" runat="server" Text='<%# Eval("PFM_Captek_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_CaptekCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_CaptekCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_CaptekCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="PFM_Gold"
                                        UniqueName="PFM_Gold" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="PFM_Gold" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_GoldCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_GoldCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_GoldCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPFM_GoldCS" runat="server" Text='<%# Eval("PFM_Gold_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPFM_GoldCU" runat="server" Text='<%# Eval("PFM_Gold_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnPFM_GoldCR" runat="server" Text='<%# Eval("PFM_Gold_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_GoldCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_GoldCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_GoldCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="PFM_NF"
                                        UniqueName="PFM_NF" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="PFM_NF" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_NFCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_NFCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_NFCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPFM_NFCS" runat="server" Text='<%# Eval("PFM_NF_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPFM_NFCU" runat="server" Text='<%# Eval("PFM_NF_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnPFM_NFCR" runat="server" Text='<%# Eval("PFM_NF_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_NFCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_NFCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_NFCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="PFM_NP"
                                        UniqueName="PFM_NP" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="PFM_NP" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_NPCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_NPCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_NPCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPFM_NPCS" runat="server" Text='<%# Eval("PFM_NP_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPFM_NPCU" runat="server" Text='<%# Eval("PFM_NP_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnPFM_NPCR" runat="server" Text='<%# Eval("PFM_NP_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_NPCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_NPCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_NPCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="PFM_NP_5YW"
                                        UniqueName="PFM_NP_5YW" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="PFM_NP_5YW" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_NP_5YWCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_NP_5YWCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPFM_NP_5YWCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPFM_NP_5YWCS" runat="server" Text='<%# Eval("PFM_NP_5YW_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPFM_NP_5YWCU" runat="server" Text='<%# Eval("PFM_NP_5YW_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnPFM_NP_5YWCR" runat="server" Text='<%# Eval("PFM_NP_5YW_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_NP_5YWCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_NP_5YWCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPFM_NP_5YWCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="Post"
                                        UniqueName="Post" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="Post" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPostCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPostCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblPostCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPostCS" runat="server" Text='<%# Eval("Post_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnPostCU" runat="server" Text='<%# Eval("Post_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnPostCR" runat="server" Text='<%# Eval("Post_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPostCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPostCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblPostCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="Removable"
                                        UniqueName="Removable" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="Removable" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblRemovableCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblRemovableCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblRemovableCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnRemovableCS" runat="server" Text='<%# Eval("Removable_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnRemovableCU" runat="server" Text='<%# Eval("Removable_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnRemovableCR" runat="server" Text='<%# Eval("Removable_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblRemovableCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblRemovableCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblRemovableCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="Temporary"
                                        UniqueName="Temporary" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="Temporary" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblTemporaryCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblTemporaryCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblTemporaryCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnTemporaryCS" runat="server" Text='<%# Eval("Temporary_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnTemporaryCU" runat="server" Text='<%# Eval("Temporary_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnTemporaryCR" runat="server" Text='<%# Eval("Temporary_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblTemporaryCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblTemporaryCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblTemporaryCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="Tilite"
                                        UniqueName="Tilite" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="Tilite" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblTiliteCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblTiliteCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblTiliteCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnTiliteCS" runat="server" Text='<%# Eval("Tilite_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnTiliteCU" runat="server" Text='<%# Eval("Tilite_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="lnkbtnTiliteCR" runat="server" Text='<%# Eval("Tilite_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblTiliteCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblTiliteCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblTiliteCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderStyle-Width="200px" DataType="System.String" HeaderText="Zirconia"
                                        UniqueName="Zirconia" Visible="false">
                                        <HeaderTemplate>
                                            <table border="0" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;" colspan="3">
                                                        <asp:Label ID="lblHeaderI" runat="server" Text="Zirconia" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblZirconiaCS" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblZirconiaCU" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                    </td>
                                                    <td style="width: 80px; text-align: center;">
                                                        <asp:Label ID="lblZirconiaCR" runat="server" Text="Redo%" Style="color: white;"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnZirconiaCS" runat="server" Text='<%# Eval("Zirconia_CS") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Amount detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnZirconiaCU" runat="server" Text='<%# Eval("Zirconia_CU") %>'
                                                            ForeColor="Blue" ToolTip="Click to view Units detail" OnClick="lnkbtnPSandPU_Click"></asp:LinkButton>
                                                    </td>
                                                    <%--<td style="text-align: center;">
                                                        <asp:LinkButton ID="lnkbtnZirconiaCR" runat="server" Text='<%# Eval("Zirconia_CR", "{0:n}") %>'
                                                            ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnCR_Click"></asp:LinkButton>
                                                    </td>--%>
                                                    <td style="text-align: center;">
                                                        <asp:Label ID="LinkButton2" runat="server" Text='<%# Eval("Zirconia_CR", "{0:n}") %>'></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <table border="1" style="width: 100%;">
                                                <tr>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblZirconiaCSValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblZirconiaCUValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td style="text-align: center; font-weight: bold;">
                                                        <asp:Label ID="lblZirconiaCRValue" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </FooterTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                            <GroupingSettings RetainGroupFootersVisibility="true" />
                        </telerik:RadGrid>
                        <%--Added by Neha--%>
                    </td>

                </tr>
            </table>
        </asp:Panel>
        <telerik:RadToolTip ID="tltpPCategoryDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="300px" Height="630px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblContact" runat="server" SkinID="lblMessage" Text="PRODUCT CATEGORY DETAILS : "></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdPCategoryDetails" runat="server" AutoGenerateColumns="false" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true" ShowFooter="true" OnItemCommand="grdPCategoryDetails_ItemCommand">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel2" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product" HeaderStyle-Width="60px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        ReadOnly="true">
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount/ Units" HeaderStyle-Width="60px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.Int32"
                                        ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <table id="AbbreviationID" runat="server">
            <tr style="color: red;">
                <td>
                    <asp:Label ID="Label5" runat="server" Text="Abbreviation:" Style="color: blue;"></asp:Label>

                </td>
                <td>&nbsp;&nbsp; &nbsp; &nbsp;&nbsp; &nbsp;
                </td>
                <td>
                    <asp:Label ID="naming" runat="server" Text="PS --> Product Sale" Style="color: blue;"></asp:Label>

                </td>
                <td>&nbsp;&nbsp; &nbsp; &nbsp;&nbsp; &nbsp;
                </td>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="PU --> Product Unit" Style="color: blue;"></asp:Label>

                </td>
                <td>&nbsp;&nbsp; &nbsp; &nbsp;&nbsp; &nbsp;
                </td>
                <td>
                    <asp:Label ID="Label3" runat="server" Text="PR --> Product Redo" Style="color: blue;"></asp:Label>

                </td>
                <td>&nbsp;&nbsp; &nbsp; &nbsp;&nbsp; &nbsp;
                </td>
                <td>
                    <asp:Label ID="Label4" runat="server" Text="PP --> Product Price" Style="color: blue;"></asp:Label>

                </td>
            </tr>

        </table>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">

                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="18" />
                    </asp:Panel>
                </td>
            </tr>
        </table>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    </form>
</body>
</html>
