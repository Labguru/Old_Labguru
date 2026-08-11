<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_RedoCasesDashboard.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_RedoCasesDashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
        .button_example {
            border: 2px solid #26759E;
            -webkit-box-shadow: #878787 0px 2px 2px;
            -moz-box-shadow: #878787 0px 2px 2px;
            box-shadow: #878787 0px 2px 2px;
            -webkit-border-radius: 15px;
            -moz-border-radius: 15px;
            border-radius: 23px;
            font-size: 13px;
            font-family: arial, helvetica, sans-serif;
            padding: 10px 20px 10px 20px;
            text-decoration: none;
            display: inline-block;
            text-shadow: 2px 2px 0 rgba(0,0,0,0.3);
            font-weight: bold;
            color: #FFFFFF;
            background-color: #606c88;
            background-image: -webkit-gradient(linear, left top, left bottom, from(#606c88), to(#3f4c6b));
            background-image: -webkit-linear-gradient(top, #606c88, #3f4c6b);
            background-image: -moz-linear-gradient(top, #606c88, #3f4c6b);
            background-image: -ms-linear-gradient(top, #606c88, #3f4c6b);
            background-image: -o-linear-gradient(top, #606c88, #3f4c6b);
            background-image: linear-gradient(to bottom, #606c88, #3f4c6b);
            filter: progid:DXImageTransform.Microsoft.gradient(GradientType=0,startColorstr=#606c88, endColorstr=#3f4c6b);
        }

            .button_example:hover {
                border: 2px solid #26759E;
                background-color: #4b546a;
                background-image: -webkit-gradient(linear, left top, left bottom, from(#4b546a), to(#2c354b));
                background-image: -webkit-linear-gradient(top, #4b546a, #2c354b);
                background-image: -moz-linear-gradient(top, #4b546a, #2c354b);
                background-image: -ms-linear-gradient(top, #4b546a, #2c354b);
                background-image: -o-linear-gradient(top, #4b546a, #2c354b);
                background-image: linear-gradient(to bottom, #4b546a, #2c354b);
                filter: progid:DXImageTransform.Microsoft.gradient(GradientType=0,startColorstr=#4b546a, endColorstr=#2c354b);
            }
    </style>
    <style type="text/css">
        .styled-button-5 {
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
    </style>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if (eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_RedoCaseDetails(varCustID, varOUID, varReportType, varDuration, varFrequncy) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_RedoCasesDashboardDets.aspx?CustID=" + varCustID + "&OUID=" + varOUID + "&ReportType=" + varReportType + "&Duration=" + varDuration + "&Frequncy=" + varFrequncy, "RadWindow1");
                oWnd.Center();
            }


        </script>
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
                });
            }

        </script>

    </telerik:RadScriptBlock>

</head>
<body>
    <form id="frmCustomerStatement" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true"
            OnClientShowing="MyClientShowing" OnClientHiding="MyClientHiding">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDiscription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnFromCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDiscription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInvoiceDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQuery" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDueToday_Today">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbHeader">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rbType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbFrequency">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnSaleAmount_Units">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAddressInformation_New">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAddressInformation_New" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDigitalOrImportant">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblScreenInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td style="width: 50px" align="center">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="REDO/CORRECTION CASES"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td style="width: 50px" align="right">
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CausesValidation="false" ForeColor="White" CommandName="Refresh"
                        TabIndex="11" OnClick="btnRefresh_Click" />
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlCustomer" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1_1" colspan="2" valign="top">
                        <asp:RadioButtonList ID="rbType" RepeatDirection="Horizontal" runat="server" OnSelectedIndexChanged="rbType_SelectedIndexChanged"
                            AutoPostBack="true">
                            <asp:ListItem Value="3038" Text="Redo" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="3040" Text="Correction"></asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td class="TD_New1">
                        <asp:Label ID="lblHeaderType" runat="server" Text="Filter on"></asp:Label>
                    </td>
                    <td class="TD1_1">
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbHeader" runat="server" TabIndex="1"
                            AutoPostBack="true" OnSelectedIndexChanged="cmbHeader_SelectedIndexChanged">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text="" />
                                <telerik:RadComboBoxItem Value="1" Text="Product" />
                                <telerik:RadComboBoxItem Value="2" Text="Product Group" />
                                <telerik:RadComboBoxItem Value="3" Text="Product Category" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                    <td class="TD_New1">
                        <asp:Label ID="lblCommon" runat="server" Text="Select"></asp:Label>
                    </td>
                    <td class="TD1_1">
                        <telerik:RadComboBox SkinID="Pages_Combo" DropDownWidth="290px" ID="cmbSubHeader" AllowCustomText="true" MarkFirstMatch="true"
                            runat="server" TabIndex="1" HighlightTemplatedItems="true">
                            <ItemTemplate>
                                <table>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkSelectHeader" runat="server" Text='<%# Eval("Description")%>' />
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
                    </td>

                    <td class="TD_New1">
                        <asp:Label ID="lblFromCustomer" runat="server" Text="Customer"></asp:Label>
                    </td>
                    <td valign="middle" class="TD1_1">
                        <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                            AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="2">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnFromCustomerCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                            OnClick="imbbtnFromCustomer_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdFCustomerID" runat="server" />
                    </td>
                    <td class="TD1_1">
                        <telerik:RadTextBox ID="txtCustomerDiscription" runat="server" SkinID="Pages_Text_ReadOnly"
                            ReadOnly="true" AutoCompleteType="Disabled" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td class="TD_New1">
                        <asp:Label ID="lblOU" runat="server" Text="Org. Unit"></asp:Label>
                    </td>
                    <td class="TD1_1">
                        <telerik:RadComboBox ID="cmbOU" runat="server" SkinID="Pages_Combo">
                        </telerik:RadComboBox>
                    </td>
                    <td class="TD1_1" align="right">
                        <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                            TabIndex="15" OnClick="btnGetDetail_Click" />
                    </td>
                </tr>
                <tr id="trComp" runat="server">
                    <td class="TD_New1">
                        <asp:Label ID="Label1" runat="server" Text="Frequncy"></asp:Label>
                    </td>
                    <td class="TD1_1" colspan="2">
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbFrequency" runat="server" TabIndex="1"
                            AutoPostBack="true" OnSelectedIndexChanged="cmbFrequency_SelectedIndexChanged">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text="All" />
                                <telerik:RadComboBoxItem Value="1" Text="Last 1 Days" />
                                <telerik:RadComboBoxItem Value="2" Text="Last 2 Days" />
                                <telerik:RadComboBoxItem Value="3" Text="Last 3 Days" />
                                <telerik:RadComboBoxItem Value="4" Text="Last 4 Days" />
                                <telerik:RadComboBoxItem Value="5" Text="Last 5 Days" />
                                <telerik:RadComboBoxItem Value="6" Text="Last 6 Days" />
                                <telerik:RadComboBoxItem Value="7" Text="Last 7 Days" Selected="true" />
                                <telerik:RadComboBoxItem Value="365" Text="Last 1 Year" />
                                <telerik:RadComboBoxItem Value="275" Text="Last 9 Months" />
                                <telerik:RadComboBoxItem Value="180" Text="Last 6 Months" />
                                <telerik:RadComboBoxItem Value="90" Text="Last 3 Months" />
                                <telerik:RadComboBoxItem Value="30" Text="Last 30 Days" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                    <td class="TD1_1">
                        <asp:Label ID="lblFilter" runat="server" Text="Filter" />
                    </td>
                    <td class="TD1_1">
                        <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDigitalOrImportant" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbDigitalOrImportant_SelectedIndexChanged">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text=" " />
                                <telerik:RadComboBoxItem Value="1" Text="Prime Customer" />
                                <telerik:RadComboBoxItem Value="2" Text="Digital Case" Visible="false" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                </tr>

            </table>
        </asp:Panel>
        <asp:Panel ID="pnlInvoiceDetail" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td colspan="2">
                        <telerik:RadGrid ID="grdInvoiceDetail" runat="server" OnPreRender="grdInvoiceDetail_PreRender"
                            AllowMultiRowEdit="true" Height="480px" AutoGenerateColumns="false" SkinID="Pages_Grid_Reports"
                            AllowPaging="true" AllowCustomPaging="true" OnNeedDataSource="grdInvoiceDetail_NeedDataSource"
                            OnPageIndexChanged="grdInvoiceDetail_PageIndexChanged" OnItemDataBound="grdInvoiceDetail_ItemDataBound"
                            TabIndex="0">
                            <MasterTableView EditMode="InPlace" Width="100%">
                                <Columns>
                                    <telerik:GridTemplateColumn UniqueName="DueInOneDay" DataField="DueInOneDay" HeaderText="Redo/Correction Cases In Last 1 Year"
                                        HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRCDueInOneDay" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true"></asp:Label>
                                            <telerik:RadGrid ID="grdDueToday_Today" runat="server" SkinID="Pages_Grid_Without_Height_Print"
                                                AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Today_ItemDataBound"
                                                OnPreRender="grdDueToday_Today_PreRender" AllowPaging="true" AllowCustomPaging="true" PageSize="10"
                                                OnPageIndexChanged="grdDueToday_Today_PageIndexChanged" GridLines="Both" ItemStyle-BorderStyle="Solid"
                                                HeaderStyle-BorderStyle="Solid" AllowSorting="true" OnSortCommand="grdDueToday_Today_SortCommand"
                                                OnItemCommand="grdDueToday_Today_ItemCommand" OnNeedDataSource="grdDueToday_Today_NeedDataSource"
                                                OnItemCreated="grdDueToday_Today_ItemCreated">
                                                <ExportSettings ExportOnlyData="false" IgnorePaging="true" FileName="Repeat Cases In Last 1 Year">
                                                    <Excel FileExtension="xls" />
                                                    <Pdf PageTitle="Report" Title="Report" />
                                                </ExportSettings>
                                                <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                    ShowFooter="true" CommandItemDisplay="Top">
                                                    <CommandItemTemplate>
                                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Download" CssClass="btn_Red"
                                                            runat="server" />
                                                    </CommandItemTemplate>
                                                    <Columns>
                                                        <telerik:GridTemplateColumn DataField="Code" UniqueName="Code" HeaderText="Office"
                                                            SortExpression="Code" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.String" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnToolTip" Style="color: Blue" runat="server" Text='<%#Eval("Code")%>'
                                                                    OnClick="lnkbtnToolTip_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                            DataType="System.String" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridTemplateColumn DataField="SaleAmount_Units" UniqueName="SaleAmount_Units" HeaderText="Sale Amount"
                                                            SortExpression="Code" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                            DataType="System.String" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnSaleAmount_Units" Style="color: Blue" runat="server" Text='<%#Eval("Sales")%>' ToolTip="Click Here to See Sale Amount"
                                                                    OnClick="lnkbtnSaleAmount_Units_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridNumericColumn DataField="Sales Unit" UniqueName="Sales Unit" HeaderText="Sales Unit" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" HeaderText="CustomerID" FooterStyle-HorizontalAlign="Center" Visible="false"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridBoundColumn DataField="New Cases" UniqueName="New Cases" HeaderText="New Cases" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Redo Cases" UniqueName="Redo Cases" HeaderText="Redo Cases" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="New Units" UniqueName="New Units" HeaderText="New Units" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Redo Units" UniqueName="Redo Units" HeaderText="Redo Units" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Cases Redo %" UniqueName="Cases Redo %" HeaderText="Redo Cases %" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Units Redo %" UniqueName="Units Redo %" HeaderText="Redo Units %" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                                <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="false">
                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                                        UseStaticHeaders="true" />
                                                    <KeyboardNavigationSettings FocusKey="G" />
                                                </ClientSettings>
                                            </telerik:RadGrid>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="DueInTwoDay" DataField="DueInTwoDay" HeaderText="Redo/Correction Cases In Last 9 Months"
                                        HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRCDueInOneDay1" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true"></asp:Label>
                                            <telerik:RadGrid ID="grdDueToday_Two" runat="server" SkinID="Pages_Grid_Without_Height_Print"
                                                AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Two_ItemDataBound"
                                                OnPreRender="grdDueToday_Two_PreRender" AllowPaging="true" AllowCustomPaging="true" PageSize="10"
                                                OnPageIndexChanged="grdDueToday_Two_PageIndexChanged" GridLines="Both" ItemStyle-BorderStyle="Solid"
                                                HeaderStyle-BorderStyle="Solid" AllowSorting="true" OnSortCommand="grdDueToday_Two_SortCommand"
                                                OnNeedDataSource="grdDueToday_Two_NeedDataSource" OnItemCreated="grdDueToday_Two_ItemCreated">
                                                <ExportSettings ExportOnlyData="false" IgnorePaging="true" FileName="Repeat Cases In Last 9 Months">
                                                    <Excel FileExtension="xls" />
                                                    <Pdf PageTitle="Report" Title="Report" />
                                                </ExportSettings>
                                                <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                    ShowFooter="true" CommandItemDisplay="Top">
                                                    <CommandItemTemplate>
                                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Download" CssClass="btn_Red"
                                                            runat="server" />
                                                    </CommandItemTemplate>
                                                    <Columns>
                                                        <telerik:GridTemplateColumn DataField="Code" UniqueName="Code" HeaderText="Office"
                                                            SortExpression="Code" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.String" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnToolTip" Style="color: Blue" runat="server" Text='<%#Eval("Code")%>'
                                                                    OnClick="lnkbtnToolTip_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                            DataType="System.String" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridTemplateColumn DataField="SaleAmount_Units" UniqueName="SaleAmount_Units" HeaderText="Sale Amount"
                                                            SortExpression="Code" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                            DataType="System.String" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnSaleAmount_Units" Style="color: Blue" runat="server" Text='<%#Eval("Sales")%>' ToolTip="Click Here to See Sale Amount"
                                                                    OnClick="lnkbtnSaleAmount_Units_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridNumericColumn DataField="Sales Unit" UniqueName="Sales Unit" HeaderText="Sales Unit" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" HeaderText="CustomerID" FooterStyle-HorizontalAlign="Center" Visible="false"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridBoundColumn DataField="New Cases" UniqueName="New Cases" HeaderText="New Cases" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Redo Cases" UniqueName="Redo Cases" HeaderText="Redo Cases" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="New Units" UniqueName="New Units" HeaderText="New Units" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Redo Units" UniqueName="Redo Units" HeaderText="Redo Units" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Cases Redo %" UniqueName="Cases Redo %" HeaderText="Redo Cases %" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Units Redo %" UniqueName="Units Redo %" HeaderText="Redo Units %" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                                <ClientSettings AllowKeyboardNavigation="true">
                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="true"
                                                        UseStaticHeaders="true" />
                                                    <KeyboardNavigationSettings FocusKey="G" />
                                                </ClientSettings>
                                            </telerik:RadGrid>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="DueInThreeDay" DataField="DueInThreeDay"
                                        HeaderText="Redo/Correction Cases In Last 6 Months" HeaderStyle-Font-Bold="true"
                                        HeaderStyle-Font-Size="Small">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRCDueInOneDay2" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true"></asp:Label>
                                            <telerik:RadGrid ID="grdDueToday_Three" runat="server" SkinID="Pages_Grid_Without_Height_Print"
                                                AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Three_ItemDataBound"
                                                OnPreRender="grdDueToday_Three_PreRender" AllowPaging="true" AllowCustomPaging="true" PageSize="10"
                                                OnPageIndexChanged="grdDueToday_Three_PageIndexChanged" GridLines="Both" ItemStyle-BorderStyle="Solid"
                                                HeaderStyle-BorderStyle="Solid" AllowSorting="true" OnSortCommand="grdDueToday_Three_SortCommand"
                                                OnNeedDataSource="grdDueToday_Three_NeedDataSource" OnItemCreated="grdDueToday_Three_ItemCreated">
                                                <ExportSettings ExportOnlyData="false" IgnorePaging="true" FileName="Repeat Cases In Last 6 Months">
                                                    <Excel FileExtension="xls" />
                                                    <Pdf PageTitle="Report" Title="Report" />
                                                </ExportSettings>
                                                <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                    ShowFooter="true" CommandItemDisplay="Top">
                                                    <CommandItemTemplate>
                                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Download" CssClass="btn_Red"
                                                            runat="server" />
                                                    </CommandItemTemplate>
                                                    <Columns>
                                                        <telerik:GridTemplateColumn DataField="Code" UniqueName="Code" HeaderText="Office"
                                                            SortExpression="Code" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.String" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnToolTip" Style="color: Blue" runat="server" Text='<%#Eval("Code")%>'
                                                                    OnClick="lnkbtnToolTip_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                            DataType="System.String" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridTemplateColumn DataField="SaleAmount_Units" UniqueName="SaleAmount_Units" HeaderText="Sale Amount"
                                                            SortExpression="Code" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                            DataType="System.String" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnSaleAmount_Units" Style="color: Blue" runat="server" Text='<%#Eval("Sales")%>' ToolTip="Click Here to See Sale Amount"
                                                                    OnClick="lnkbtnSaleAmount_Units_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridNumericColumn DataField="Sales Unit" UniqueName="Sales Unit" HeaderText="Sales Unit" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" HeaderText="CustomerID" FooterStyle-HorizontalAlign="Center" Visible="false"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridBoundColumn DataField="New Cases" UniqueName="New Cases" HeaderText="New Cases" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Redo Cases" UniqueName="Redo Cases" HeaderText="Redo Cases" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="New Units" UniqueName="New Units" HeaderText="New Units" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Redo Units" UniqueName="Redo Units" HeaderText="Redo Units" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Cases Redo %" UniqueName="Cases Redo %" HeaderText="Redo Cases %" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Units Redo %" UniqueName="Units Redo %" HeaderText="Redo Units %" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                                <ClientSettings AllowKeyboardNavigation="true">
                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="true"
                                                        UseStaticHeaders="true" />
                                                    <KeyboardNavigationSettings FocusKey="G" />
                                                </ClientSettings>
                                            </telerik:RadGrid>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="DueInFourDay" DataField="DueInFourDay" HeaderText="Redo/Correction Cases In Last 3 Months"
                                        HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRCDueInOneDay4" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true"></asp:Label>
                                            <telerik:RadGrid ID="grdDueToday_Four" runat="server" SkinID="Pages_Grid_Without_Height_Print"
                                                AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Four_ItemDataBound"
                                                OnPreRender="grdDueToday_Four_PreRender" AllowPaging="true" AllowCustomPaging="true" PageSize="10"
                                                OnPageIndexChanged="grdDueToday_Four_PageIndexChanged" GridLines="Both" ItemStyle-BorderStyle="Solid"
                                                HeaderStyle-BorderStyle="Solid" AllowSorting="true" OnSortCommand="grdDueToday_Four_SortCommand"
                                                OnNeedDataSource="grdDueToday_Four_NeedDataSource" OnItemCreated="grdDueToday_Four_ItemCreated">
                                                <ExportSettings ExportOnlyData="false" IgnorePaging="true" FileName="Repeat Cases In Last 3 Months">
                                                    <Excel FileExtension="xls" />
                                                    <Pdf PageTitle="Report" Title="Report" />
                                                </ExportSettings>
                                                <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                    ShowFooter="true" CommandItemDisplay="Top">
                                                    <CommandItemTemplate>
                                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Download" CssClass="btn_Red"
                                                            runat="server" />
                                                    </CommandItemTemplate>
                                                    <Columns>
                                                        <telerik:GridTemplateColumn DataField="Code" UniqueName="Code" HeaderText="Office"
                                                            SortExpression="Code" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.String" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnToolTip" Style="color: Blue" runat="server" Text='<%#Eval("Code")%>'
                                                                    OnClick="lnkbtnToolTip_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                            DataType="System.String" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridTemplateColumn DataField="SaleAmount_Units" UniqueName="SaleAmount_Units" HeaderText="Sale Amount"
                                                            SortExpression="Code" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                            DataType="System.String" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnSaleAmount_Units" Style="color: Blue" runat="server" Text='<%#Eval("Sales")%>' ToolTip="Click Here to See Sale Amount"
                                                                    OnClick="lnkbtnSaleAmount_Units_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridNumericColumn DataField="Sales Unit" UniqueName="Sales Unit" HeaderText="Sales Unit" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" HeaderText="CustomerID" FooterStyle-HorizontalAlign="Center" Visible="false"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridBoundColumn DataField="New Cases" UniqueName="New Cases" HeaderText="New Cases" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Redo Cases" UniqueName="Redo Cases" HeaderText="Redo Cases" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="New Units" UniqueName="New Units" HeaderText="New Units" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Redo Units" UniqueName="Redo Units" HeaderText="Redo Units" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Cases Redo %" UniqueName="Cases Redo %" HeaderText="Redo Cases %" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Units Redo %" UniqueName="Units Redo %" HeaderText="Redo Units %" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                                <ClientSettings AllowKeyboardNavigation="true">
                                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="true"
                                                        UseStaticHeaders="true" />
                                                    <KeyboardNavigationSettings FocusKey="G" />
                                                </ClientSettings>
                                            </telerik:RadGrid>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="DueInFiveDay" DataField="DueInFiveDay" HeaderText="Redo/Correction Cases In Last 30 Days"
                                        HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRCDueInOneDay5" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true"></asp:Label>
                                            <telerik:RadGrid ID="grdDueToday_Five" runat="server" SkinID="Pages_Grid_Without_Height_Print"
                                                AllowMultiRowEdit="true" Height="400px" OnItemDataBound="grdDueToday_Five_ItemDataBound"
                                                OnPreRender="grdDueToday_Five_PreRender" AllowPaging="true" AllowCustomPaging="true" PageSize="10"
                                                OnPageIndexChanged="grdDueToday_Five_PageIndexChanged" Width="250px" GridLines="Both"
                                                ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AllowSorting="true"
                                                OnSortCommand="grdDueToday_Five_SortCommand" OnNeedDataSource="grdDueToday_Five_NeedDataSource" OnItemCreated="grdDueToday_Five_ItemCreated">
                                                <ExportSettings ExportOnlyData="false" IgnorePaging="true" FileName="Repeat Cases In Last 30 Days">
                                                    <Excel FileExtension="xls" />
                                                    <Pdf PageTitle="Report" Title="Report" />
                                                </ExportSettings>
                                                <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                    ShowFooter="true" CommandItemDisplay="Top">
                                                    <CommandItemTemplate>
                                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Download" CssClass="btn_Red"
                                                            runat="server" />
                                                    </CommandItemTemplate>
                                                    <Columns>
                                                        <telerik:GridTemplateColumn DataField="Code" UniqueName="Code" HeaderText="Office"
                                                            SortExpression="Code" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.String" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnToolTip" Style="color: Blue" runat="server" Text='<%#Eval("Code")%>'
                                                                    OnClick="lnkbtnToolTip_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                            DataType="System.String" ReadOnly="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridTemplateColumn DataField="SaleAmount_Units" UniqueName="SaleAmount_Units" HeaderText="Sale Amount"
                                                            SortExpression="Code" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                            DataType="System.String" ReadOnly="true">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnSaleAmount_Units" Style="color: Blue" runat="server" Text='<%#Eval("Sales")%>' ToolTip="Click Here to See Sale Amount"
                                                                    OnClick="lnkbtnSaleAmount_Units_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridNumericColumn DataField="Sales Unit" UniqueName="Sales Unit" HeaderText="Sales Unit" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" HeaderText="CustomerID" FooterStyle-HorizontalAlign="Center" Visible="false"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" ">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridBoundColumn DataField="New Cases" UniqueName="New Cases" HeaderText="New Cases" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Redo Cases" UniqueName="Redo Cases" HeaderText="Redo Cases" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="New Units" UniqueName="New Units" HeaderText="New Units" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Redo Units" UniqueName="Redo Units" HeaderText="Redo Units" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Cases Redo %" UniqueName="Cases Redo %" HeaderText="Redo Cases %" FooterStyle-HorizontalAlign="Center"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                            DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Units Redo %" UniqueName="Units Redo %" HeaderText="Redo Units %"
                                                            HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" FooterStyle-HorizontalAlign="Center"
                                                            DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                                <ClientSettings AllowKeyboardNavigation="true">
                                                    <Scrolling AllowScroll="false" SaveScrollPosition="false" EnableVirtualScrollPaging="true"
                                                        UseStaticHeaders="true" />
                                                    <KeyboardNavigationSettings FocusKey="G" />
                                                </ClientSettings>
                                            </telerik:RadGrid>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                    ScrollHeight="50px" UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                    <telerik:RadToolTip ID="tltpDataOffice" Position="TopCenter" Animation="Resize" runat="server"
                        IsClientID="true" ManualClose="true" Skin="Web20" Width="500px" Height="425px"
                        ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                        <asp:Label ID="lblRecords" runat="server" Text="6th Month Sales Units/Amount" Style="font-weight: bold; color: blue;"></asp:Label>
                        <telerik:RadGrid ID="grdAddressInformation_New" runat="server"
                            HeaderStyle-Wrap="true" HeaderStyle-Width="200px" ShowFooter="true"
                            SkinID="Pages_Grid_Without_Height_Export"
                            TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="false" OnItemCreated="grdAddressInformation_New_ItemCreated">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Sale Amount/Units">
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Download"
                                        runat="server" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Month/Year" UniqueName="Month/Year" HeaderText="Month/Year"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Sale Units" UniqueName="Sale Units" HeaderText="Sale Units" FooterStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Sale Amount" UniqueName="Sale Amount" HeaderText="Sale Amount" FooterStyle-HorizontalAlign="Center"
                                        HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true">
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="false">
                                <Scrolling AllowScroll="false" SaveScrollPosition="false" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </telerik:RadToolTip>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                </tr>
            </table>
        </asp:Panel>
        <telerik:RadToolTip ID="tltpPageLoadMessage" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
           
            <table>
                <tr>
                    <td></td>
                    <td></td>
                </tr>

            </table>
            <table class="PanelTable" border="0">
               

             
                 <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="1">
                            <tr>
                                <td align="center"><span class="blinking" style="color:red; font-weight: bold; font-size: 20px">&#9888; Warning!!! &#9888;</span></td>
                            </tr>

                           <%--  <tr style="color:red; font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <span>
                                        <label  id="PageLoadMsg" runat="server"></label>
                                     </span>

                                </td>
                            </tr>--%>

                            <tr style="color:blue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;background-color: gold;">
                                <td>

                                    <h4><span><span>Dear Labguru Users,</span></span></h4>
                                    <h4><span> 
                                        
                                     This page will not be available from 1st Jan. 2022 please login into new labguru updated version on below URL :
                                        <br />
                                       
                                        <asp:HyperLink id="HyperLiveUrl" 
                                             
                                              Target="_new"
                                              runat="server"
                                            style="color: blue;
                                                font-family: 'Arial, Helvetica, sans-serif';
                                                font-size: 20px;
                                                font-weight: bolder;"/>  

                                     </span></h4>
                                          <h4> <span>
                                       
                                           Your user credentials remain the same.<br />
                                              <br />
                                          If you have any question please contact Labguru Team - 9702844758  <h4><span><span>
                                          </span></span></h4>
                                </td>
                            </tr>
                            <tr style="color:deepskyblue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <h4><span> 
                                        Thanks for your kind support </span>
                                        <span> 
                                            <br />
                                            TEAM LABGURU.&nbsp;</span></h4>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                
                
            </table>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>

        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
