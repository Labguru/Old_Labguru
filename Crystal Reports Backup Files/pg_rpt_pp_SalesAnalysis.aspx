<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_SalesAnalysis.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_SalesAnalysis" Theme="DentaSoftSkin"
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

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function CheckAll() {
                $(document).ready(function () {
                    debugger;
                    $('#cmbOU_i0_chkOU').click(function (event) {  //on click 
                        if (this.checked) { // check select status
                            $('#cmbOU_DropDown input').attr("checked", true);
                        } else {
                            $('#cmbOU_DropDown input').removeAttr("checked");
                        }
                    });
                });
            }

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>

    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            font-size: large;
        }

        .button-success {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: smaller;
        }

        #tblGrid tr td {
            padding: 3px;
            word-wrap: break-word;
        }

        .up {
            width: 14px;
            height: 7px;
            background-position: -30px -5px;
            margin: 5px 0;
            overflow: hidden;
            color: green;
        }

        .dn {
            width: 14px;
            height: 7px;
            background-position: -48px -5px;
            margin: 5px 0;
            overflow: hidden;
        }
    </style>

</head>
<body>
    <form id="frmLabguruReports" runat="server" defaultbutton="btnrdwinClose">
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisReport1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisReport2" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="imgbtnCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSalesAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSA_Others" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysis" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSalesAnalysis">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSalesAnalysis" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="grdSA_Others">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdSA_Others" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbState">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisReport1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerArea" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomerArea">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisReport1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCity">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlSalesAnalysisReport1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SALES ANALYSIS REPORT" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlSalesAnalysisReport" runat="server">

                    <table width="100%" border="0">
                        <tr>
                            <td valign="top">
                                <asp:Panel ID="pnlSalesAnalysisReport1" runat="server">
                                    <table class="PanelTable" border="0" width="100%">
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
                                                <asp:Label ID="lblOU" runat="server" Text="Organization Unit" SkinID="RequiredField"></asp:Label>
                                            </td>
                                            <td colspan="2">

                                                <telerik:RadComboBox ID="cmbOU" runat="server" SkinID="Pages_Combo" DropDownWidth="200px">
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
                                            <td colspan="2">
                                                <asp:Label ID="lblCriteria" runat="server" Text="Comparison Criteria" SkinID="RequiredField"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCriteria" Enabled="false" runat="server" TabIndex="2" OnSelectedIndexChanged="cmbCriteria_SelectedIndexChanged" AutoPostBack="true">
                                                    <Items>
                                                        <telerik:RadComboBoxItem Value="0" Text="" />
                                                        <telerik:RadComboBoxItem Value="1" Text="Yearly" Selected="true" />
                                                        <telerik:RadComboBoxItem Value="2" Text="Quarterly" />
                                                        <telerik:RadComboBoxItem Value="3" Text="Monthly" />
                                                    </Items>
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <asp:Label ID="lblRowLabels" runat="server" Text="Row Labels" SkinID="RequiredField"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbRowLabel" runat="server" TabIndex="2" OnSelectedIndexChanged="cmbCriteria_SelectedIndexChanged" AutoPostBack="true">
                                                    <Items>
                                                        <telerik:RadComboBoxItem Value="0" Text="" />
                                                        <telerik:RadComboBoxItem Value="1" Text="Organisation Unit" Selected="true" />
                                                        <telerik:RadComboBoxItem Value="2" Text="Sales Territory" />
                                                        <telerik:RadComboBoxItem Value="3" Text="Sales City" />
                                                        <telerik:RadComboBoxItem Value="4" Text="Sales Station" />
                                                        <telerik:RadComboBoxItem Value="5" Text="Sales Area" />
                                                        <telerik:RadComboBoxItem Value="6" Text="Customer" />
                                                        <telerik:RadComboBoxItem Value="7" Text="Product Category" />
                                                        <telerik:RadComboBoxItem Value="8" Text="Product Group" />
                                                        <telerik:RadComboBoxItem Value="9" Text="Product" />
                                                    </Items>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td colspan="2">
                                                <asp:Label ID="lblColumnLabels" runat="server" Text="Column Labels"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbColumnLabel" runat="server" TabIndex="2" OnSelectedIndexChanged="cmbCriteria_SelectedIndexChanged" AutoPostBack="true">
                                                    <Items>
                                                        <telerik:RadComboBoxItem Value="0" Text="" Selected="true" />
                                                        <telerik:RadComboBoxItem Value="1" Text="Organisation Unit" />
                                                        <telerik:RadComboBoxItem Value="2" Text="Product Category" Visible="false"  />
                                                        <telerik:RadComboBoxItem Value="3" Text="Product Group" Visible="false" />
                                                    </Items>
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                       
                                        <tr>
                                            
                                            <td colspan="2">
                                                <asp:Label ID="lblSalesState" runat="server" Text="State"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbState" runat="server" TabIndex="3" AutoPostBack="true" OnSelectedIndexChanged="cmbState_SelectedIndexChanged">
                                                </telerik:RadComboBox>
                                            </td>
                                            <td colspan="2">
                                                <asp:Label ID="lblCustomerArea" runat="server" Text="Cust. Area"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomerArea" runat="server" TabIndex="3" AutoPostBack="true" OnSelectedIndexChanged="cmbCustomerArea_SelectedIndexChanged">
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <asp:Label ID="Label3" runat="server" Text="City"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCity" runat="server" TabIndex="3" AutoPostBack="true" OnSelectedIndexChanged="cmbCity_SelectedIndexChanged">
                                                </telerik:RadComboBox>
                                            </td>
                                            <td colspan="2">
                                                <asp:Label ID="Label4" runat="server" Text="Station"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbStation" runat="server" TabIndex="3">
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                         <tr>
                                            <td colspan="2">
                                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="4">
                                                </telerik:RadTextBox>
                                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="~/Image/Component_Search.png"
                                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                            </td>
                                            <td colspan="4">
                                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                                    AutoCompleteType="Disabled" TabIndex="-1" Width="270px">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        
                                        <tr>
                                            <td colspan="8" align="right">
                                                <asp:Button ID="btnGetDetails" runat="server" Text="Show" CssClass="btn_TurGreen"
                                                    ValidationGroup="GetDetailsValidation" OnClick="btnGetDetails_Click" TabIndex="21" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </td>
                            <td valign="top">
                                <asp:Panel ID="pnlSalesAnalysisReport2" runat="server">
                                    <table class="PanelTable" border="0" width="100%">
                                        <tr>
                                            <td class="TD1_1"></td>
                                            <td class="TD1_3"></td>
                                            <td class="TD1_3"></td>
                                            <td class="TD1_3"></td>
                                            <td class="TD1_3"></td>
                                            <td class="TD1_3"></td>
                                            <td class="TD1_3"></td>
                                            <td class="TD1_3"></td>
                                        </tr>
                                        <tr>
                                            <td valign="top" colspan="4">
                                                <asp:Label ID="lblCompare" runat="server" Text="Filter" SkinID="RequiredField"></asp:Label>
                                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" Width="190px" ID="cmbCompareYear" runat="server" TabIndex="2">
                                                </telerik:RadComboBox>
                                            </td>
                                            <td valign="top" colspan="4">
                                                <asp:Label ID="lblCompareWith" runat="server" Text="With" SkinID="RequiredField"></asp:Label>
                                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" Width="190px" ID="cmbCompareWith"
                                                    runat="server" TabIndex="2">
                                                </telerik:RadComboBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" colspan="2">

                                                <telerik:RadListBox ID="cmbCompareMonth" runat="server" Height="100px" Width="95px" ButtonSettings-ShowTransfer="false" ButtonSettings-ShowTransferAll="true"
                                                    AllowTransfer="true" TransferToID="cmbCompareMonthandtrnsfrto" AllowTransferOnDoubleClick="true" TransferMode="Copy" ValidateRequestMode="Disabled"
                                                    AutoPostBackOnTransfer="true" AutoPostBackOnDelete="true"
                                                    TabIndex="2">
                                                </telerik:RadListBox>
                                            </td>

                                            <td valign="top" colspan="2">
                                                <telerik:RadListBox ID="cmbCompareMonthandtrnsfrto" runat="server" Height="100px" Width="95px" AllowAutomaticUpdates="false"
                                                    AutoPostBackOnTransfer="true" AutoPostBackOnDelete="true"
                                                    AllowDelete="true" TabIndex="2">
                                                </telerik:RadListBox>
                                            </td>

                                            <td colspan="2" valign="top">

                                                <telerik:RadListBox ID="cmbCompareWithMonth" runat="server" Height="100px" Width="95px" AutoPostBackOnTransfer="true" AutoPostBackOnDelete="true"
                                                    EnableDragAndDrop="true" AllowTransferDuplicates="false" SelectionMode="Single" AllowTransfer="true" Style=""
                                                    ButtonSettings-ShowTransfer="false" ButtonSettings-ShowTransferAll="true" EnableTheming="true"
                                                    TransferToID="cmbCompareWithMonthandtrnsfrto" AllowTransferOnDoubleClick="true" TransferMode="Copy"
                                                    TabIndex="2">
                                                </telerik:RadListBox>
                                            </td>
                                            <td valign="top" colspan="2">
                                                <telerik:RadListBox ID="cmbCompareWithMonthandtrnsfrto" runat="server" Height="100px" Width="95px" AutoPostBackOnTransfer="true" AutoPostBackOnDelete="true"
                                                    AllowDelete="true" TabIndex="2">
                                                </telerik:RadListBox>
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

        <asp:Panel ID="pnlSalesAnalysis" runat="server">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label2" runat="server" Text="Sales Analysis" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <br />
                    <asp:Button ID="btnExpandAll" CssClass="Button" Text="Expand All" OnClick="btnExpandAll_Click" Visible="false"
                        Style="color: Green" runat="server" />
                    <asp:CheckBox ID="chkExport" runat="server" Text="Export To Excel Directly" Visible="false" />
                    <telerik:RadGrid ID="grdSalesAnalysis" runat="server" OnPreRender="grdSalesAnalysis_PreRender" Width="100%" 
                        ClientSettings-Scrolling-AllowScroll="true" SkinID="Pages_Grid_ForExport_AutoColumn"
                        AllowMultiRowEdit="true" Height="400px" AutoGenerateColumns="false" Skin="Simple"
                        OnNeedDataSource="grdSalesAnalysis_NeedDataSource" OnItemDataBound="grdSalesAnalysis_ItemDataBound"
                        TabIndex="-1" GridLines="Both" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                        OnItemCreated="grdSalesAnalysis_ItemCreated">
                        <ClientSettings>
                            <Scrolling AllowScroll="True" UseStaticHeaders="True"
                                SaveScrollPosition="True" />
                        </ClientSettings>
                        <ExportSettings Excel-Format="Html" ExportOnlyData="false" FileName="Sales Analysis">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" TableLayout="Auto" GroupsDefaultExpanded="false"
                            GroupLoadMode="Client" ShowGroupFooter="false" ShowFooter="true">
                            <Columns>
                                <telerik:GridTemplateColumn HeaderStyle-Width="250px" DataType="System.String" HeaderText="Code" UniqueName="Code" HeaderStyle-VerticalAlign="Top">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td rowspan="3" style="text-align: center; font-weight: bold; width: 100%" colspan="8">
                                                    <asp:Label ID="lblHeaderID1" runat="server" Text="" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                            </tr>
                                            <tr></tr>

                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>

                                                <td style="text-align: left; width: 80px;" colspan="8">
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("code") %>'></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>

                                                <td style="text-align: left; width: 80px;" colspan="5">
                                                    <asp:Label ID="lblCode" runat="server" Text="Total:"></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Jan"
                                    UniqueName="1">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;" id="tblGrid">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_1" runat="server" Text="Jan" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_1" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_1" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl3" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYJanUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYJanAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWJanUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWJanAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>


                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="Label1" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="Label5" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label80" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_1" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_1" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_1" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_1" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_1" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_1" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_1" runat="server" ImageUrl="" />
                                                </td>

                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_1" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_1" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_1" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_1" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_1" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_1" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Feb"
                                    UniqueName="2">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_2" runat="server" Text="Feb" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_2" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_2" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl6" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYFebUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYFebAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWFebUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWFebAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarFebUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarFebAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label81" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_2" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_2" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_2" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_2" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_2" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_2" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_2" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_2" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_2" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_2" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_2" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_2" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_2" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Mar"
                                    UniqueName="3">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_3" runat="server" Text="Mar" Style="color: white;"> </asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_3" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_3" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl9" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYMarUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYMarAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWMarUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWMarAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarMarUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarMarAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label82" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_3" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_3" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_3" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_3" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_3" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_3" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_3" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_3" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_3" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_3" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_3" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_3" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_3" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Apr"
                                    UniqueName="4">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_4" runat="server" Text="Apr" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_4" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_4" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl12" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYAprUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYAprAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWAprUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWAprAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarAprUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarAprAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label83" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_4" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_4" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_4" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_4" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_4" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_4" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_4" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_4" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_4" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_4" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_4" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_4" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_4" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="May"
                                    UniqueName="5">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_5" runat="server" Text="May" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_5" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_5" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lblCY_511" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYMayUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYMayAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWMayUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWMayAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarMayUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarMayAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label84" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_5" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_5" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_5" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_5" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_5" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_5" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_5" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_5" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_5" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_5" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_5" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_5" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_5" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Jun"
                                    UniqueName="6">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_6" runat="server" Text="Jun" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_6" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_6" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl18" runat="server" Text="Variance" Style="color: white;"> </asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYJunUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYJunAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWJunUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWJunAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarJunUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarJunAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_6" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_6" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_6" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_6" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_6" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_6" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_6" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_6" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_6" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_6" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_6" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_6" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_6" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Jul"
                                    UniqueName="7">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_7" runat="server" Text="Jul" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_7" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_7" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl21" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYJulUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYJulAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWJulUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWJulAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarJulUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarJulAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label86" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_7" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_7" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_7" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_7" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_7" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_7" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_7" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_7" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_7" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_7" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_7" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_7" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_7" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Aug"
                                    UniqueName="8">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_8" runat="server" Text="Aug" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_8" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_8" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl24" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYAugUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYAugAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWAugUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWAugAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarAugUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarAugAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label87" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_8" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_8" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_8" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_8" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_8" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_8" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_8" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_8" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_8" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_8" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_8" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_8" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_8" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Sep"
                                    UniqueName="9">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_9" runat="server" Text="Sep" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_9" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_9" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="LBHGG" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYSepUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYSepAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWSepUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWSepAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarSepUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarSepAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label88" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_9" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_9" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_9" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_9" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_9" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_9" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_9" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_9" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_9" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_9" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_9" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_9" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_9" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Oct"
                                    UniqueName="10">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_10" runat="server" Text="Oct" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_10" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_10" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl30" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYOctUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYOctAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWOctUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWOctAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarOctUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarOctAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label89" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_10" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_10" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_10" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_10" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_10" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_Amount_10" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_10" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_10" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_10" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_10" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_10" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_10" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_Amount_10" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Nov"
                                    UniqueName="11">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_11" runat="server" Text="Nov" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_11" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_11" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl33" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYNovUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYNovAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWNovUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWNovAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarNovUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarNovAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label90" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_11" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_11" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_11" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_11" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_11" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_11" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_11" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_11" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_11" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_11" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_11" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_11" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_11" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Dec"
                                    UniqueName="12">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_12" runat="server" Text="Dec" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_12" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_12" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl36" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYDecUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYDecAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWDecUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWDecAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarDecUnits" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarDecAmount" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label91" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_12" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_12" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_12" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_12" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_12" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_12" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_12" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_12" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_12" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_12" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_12" runat="server" Text=""></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_12" runat="server" Text=""></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Amount_12" runat="server" Text=""></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Sum"
                                    UniqueName="Sum">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%; color: white;">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_CY" runat="server" Text="Sum" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblSum_CY" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblSum_Cw" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="4">
                                                    <asp:Label ID="lbl361" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYDecUnits1" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYDecAmount1" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWDecUnits1" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWDecAmount1" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarDecUnits1" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblVarDecAmount1" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label92" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_121" runat="server" Text='<%# Eval("CW_Units_Sum", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_121" runat="server" Text='<%# Eval("CW_Amount_Sum", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_121" runat="server" Text='<%# Eval("CY_Units_Sum", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_121" runat="server" Text='<%# Eval("CY_Amount_Sum", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_Units_121" runat="server" Text='<%# Eval("var_Units_sum", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="Var_Amount_121" runat="server" Text='<%# Eval("var_Amount_sum", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_111" runat="server" ImageUrl="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Units_Sum" runat="server" Text='<%# Eval("CW_Units_Sum", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_Sum" runat="server" Text='<%# Eval("CW_Amount_Sum", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Units_Sum" runat="server" Text='<%# Eval("CY_Units_Sum", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_Sum" runat="server" Text='<%# Eval("CY_Amount_Sum", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="var_Units_sum" runat="server" Text='<%# Eval("var_Units_sum", "{0:n}") %>'></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center;">
                                                    <asp:Label ID="var_Amount_sum" runat="server" Text='<%# Eval("var_Amount_sum", "{0:n}") %>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>


                            </Columns>
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                    Style="color: Green" runat="server"  />
                            </CommandItemTemplate>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="true" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                        <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                    </telerik:RadGrid>

                    <telerik:RadGrid ID="grdSA_Others" runat="server" OnPreRender="grdSA_Others_PreRender" Width="100%" 
                        ClientSettings-Scrolling-AllowScroll="true" SkinID="Pages_Grid_ForExport_AutoColumn"
                        AllowMultiRowEdit="true" Height="400px" AutoGenerateColumns="false" Skin="Simple"
                        OnNeedDataSource="grdSA_Others_NeedDataSource" OnItemDataBound="grdSA_Others_ItemDataBound"
                        TabIndex="-1" GridLines="Both" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" OnItemCreated="grdSA_Others_ItemCreated">
                        <ClientSettings>
                            <Scrolling AllowScroll="True" UseStaticHeaders="True"
                                SaveScrollPosition="True" />
                        </ClientSettings>
                        <ExportSettings Excel-Format="Html" ExportOnlyData="false" FileName="Sales Analysis">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" TableLayout="Auto" GroupsDefaultExpanded="false"
                            GroupLoadMode="Client" ShowGroupFooter="false" ShowFooter="true">
                            <Columns>
                                <telerik:GridTemplateColumn HeaderStyle-Width="250px" DataType="System.String" HeaderText="Code" UniqueName="Code" HeaderStyle-VerticalAlign="Top">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td rowspan="3" style="text-align: center; font-weight: bold; width: 100%" colspan="8">
                                                    <asp:Label ID="lblHeaderID1" runat="server" Text="" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                            </tr>
                                            <tr></tr>

                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>

                                                <td style="text-align: left; width: 80px;" colspan="8">
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("code_1") %>'></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>

                                                <td style="text-align: left; width: 80px;" colspan="5">
                                                    <asp:Label ID="lblCode" runat="server" Text="Total:"></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderStyle-Width="560px" DataType="System.String" HeaderText="Jan"
                                    UniqueName="1">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%;" id="tblGrid">
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="8">
                                                    <asp:Label ID="lblHeader_1" runat="server" Text="Jan" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCW_1" runat="server" Text="CompareYear" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="lblCY_1" runat="server" Text="CompareWith" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="text-align: center; font-weight: bold;" colspan="3">
                                                    <asp:Label ID="lbl3" runat="server" Text="Variance" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYJanUnits" runat="server" Text="Units" Style="color: white;" ></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCYJanAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>

                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWJanUnits" runat="server" Text="Units" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="lblCWJanAmount" runat="server" Text="Amount" Style="color: white;"></asp:Label>
                                                </td>


                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="Label1" runat="server" Text="Units (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;">
                                                    <asp:Label ID="Label5" runat="server" Text="Amount (%)" Style="color: white;"></asp:Label>
                                                </td>
                                                <td style="width: 70px; text-align: center; font-weight: bold;" colspan="2">
                                                    <asp:Label ID="Label80" runat="server" Text="?" Style="color: white;"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="width: 20px; text-align: center;">
                                                    <asp:Label ID="CW_Units_1" runat="server" Text='<%# Eval("CW_Units_1", "{0:n}") %>'  ></asp:Label>
                                                </td>
                                                <td style="width: 20px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_1" runat="server" Text='<%# Eval("CW_Amount_1", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="width: 20px; text-align: center;">
                                                    <asp:Label ID="CY_Units_1" runat="server" Text='<%# Eval("CY_Units_1", "{0:n}") %>'  ></asp:Label>
                                                </td>
                                                <td style="width: 20px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_1" runat="server" Text='<%# Eval("CY_Amount_1", "{0:n}") %>'   ></asp:Label>
                                                </td>

                                                <td style="width: 20px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_1" runat="server" Text='<%# Eval("Var_Units_1", "{0:n}") %>' ></asp:Label>
                                                </td>
                                                <td style="width: 20px; text-align: center;"> 
                                                    <asp:Label ID="Var_CY_Amount_1" runat="server" Text='<%# Eval("Var_Amount_1", "{0:n}") %>'  ></asp:Label>
                                                </td>

                                                <td style="width: 20px; text-align: center;">
                                                    <asp:Image ID="img_CW_Units_1" runat="server" ImageUrl="" />
                                                </td>

                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                 <td style="width: 20px; text-align: center;">
                                                    <asp:Label ID="CW_Units_1" runat="server" Text='<%# Eval("CW_Units_1", "{0:n}") %>'  ></asp:Label>
                                                </td>
                                                <td style="width: 20px; text-align: center;">
                                                    <asp:Label ID="CW_Amount_1" runat="server" Text='<%# Eval("CW_Amount_1", "{0:n}") %>'></asp:Label>
                                                </td>

                                                <td style="width: 40px; text-align: center;">
                                                    <asp:Label ID="CY_Units_1" runat="server" Text='<%# Eval("CY_Units_1", "{0:n}") %>'  ></asp:Label>
                                                </td>
                                                <td style="width: 40px; text-align: center;">
                                                    <asp:Label ID="CY_Amount_1" runat="server" Text='<%# Eval("CY_Amount_1", "{0:n}") %>'   ></asp:Label>
                                                </td>

                                                <td style="width: 40px; text-align: center;">
                                                    <asp:Label ID="Var_CY_Units_1" runat="server" Text='<%# Eval("Var_Units_1", "{0:n}") %>' ></asp:Label>
                                                </td>
                                                <td style="width: 40px; text-align: center;"> 
                                                    <asp:Label ID="Var_CY_Amount_1" runat="server" Text='<%# Eval("Var_Amount_1", "{0:n}") %>'  ></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </telerik:GridTemplateColumn>

                                   


                            </Columns>
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                    Style="color: Green" runat="server"  />
                            </CommandItemTemplate>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="true" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                        <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>
        <%--*************************************************************************************************************************************************--%>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="54" />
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
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="GetDetailsValidation"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvcmbOU" runat="server" ControlToValidate="cmbOU"
                Display="None" ErrorMessage="Please Select Organisation Unit." SetFocusOnError="True" ValidationGroup="GetDetailsValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvcmbCriteria" runat="server" ControlToValidate="cmbCriteria"
                Display="None" ErrorMessage="Please Select Comparison Criteria." SetFocusOnError="True" ValidationGroup="GetDetailsValidation"></asp:RequiredFieldValidator>
            <%--   <asp:RequiredFieldValidator ID="rqfvcmbCompareMonth" runat="server" ControlToValidate="cmbCompareMonth"
                Display="None" ErrorMessage="Please Select Month(s) To Compare." SetFocusOnError="True" ValidationGroup="GetDetailsValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvcmbCompareWith" runat="server" ControlToValidate="cmbCompareWith"
                Display="None" ErrorMessage="Please Select Year To Compare With." SetFocusOnError="True" ValidationGroup="GetDetailsValidation"></asp:RequiredFieldValidator>
            <%--  <asp:RequiredFieldValidator ID="rqfvcmbCompareWithMonth" runat="server" ControlToValidate="cmbCompareWithMonth"
                Display="None" ErrorMessage="Please Select Month(s) To Compare With." SetFocusOnError="True" ValidationGroup="GetDetailsValidation" ></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="cmbRowLabel"
                Display="None" ErrorMessage="Please Select Row Label." SetFocusOnError="True" ValidationGroup="GetDetailsValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>

