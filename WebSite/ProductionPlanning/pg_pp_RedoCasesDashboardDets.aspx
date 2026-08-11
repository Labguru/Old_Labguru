<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_RedoCasesDashboardDets.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_RedoCasesDashboardDets" Theme="DentaSoftSkin"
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

            function Open_RedoCaseDetails_Details(varCustomer, varOffice, varOUID, varReportType, varDuration, varDoctor, varGroup, varFilter) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_RedoCasesDashboardDetails.aspx?Customer=" + varCustomer + "&Office=" + varOffice + "&OUID=" + varOUID + "&ReportType=" + varReportType + "&Duration=" + varDuration + "&Doctor=" + varDoctor + "&Group=" + varGroup + "&Filter=" + varFilter, "RadWindow1");
                oWnd.Center();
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInvoiceDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOffice">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbDoctors" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td style="width: 50px" align="right">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="REDO/CORRECTION CASES DETAILS"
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
                    <td class="TD_New1">
                        <asp:Label ID="lblHeaderType" runat="server" Text="Office"></asp:Label>
                    </td>
                    <td class="TD1_1">
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbOffice" runat="server" TabIndex="1"
                            AutoPostBack="true" OnSelectedIndexChanged="cmbOffice_SelectedIndexChanged">
                        </telerik:RadComboBox>
                    </td>
                    <td class="TD_New1">
                        <asp:Label ID="lblCommon" runat="server" Text="Doctor"></asp:Label>
                    </td>
                    <td class="TD1_1">
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDoctors" runat="server" TabIndex="2">
                        </telerik:RadComboBox>
                    </td>
                    <td class="TD_New1">
                        <asp:Label ID="Label1" runat="server" Text="Group by"></asp:Label>
                    </td>
                    <td class="TD1_1">
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbHeader" runat="server" TabIndex="3">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text="" />
                                <telerik:RadComboBoxItem Value="1" Text="Product" />
                                <telerik:RadComboBoxItem Value="2" Text="Product Group" />
                                <telerik:RadComboBoxItem Value="3" Text="Product Category" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                    <td class="TD1_1" align="right">
                        <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                            TabIndex="4" OnClick="btnGetDetail_Click"  />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlInvoiceDetail" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td colspan="2">
                        <telerik:RadGrid ID="grdInvoiceDetail" runat="server" OnPreRender="grdInvoiceDetail_PreRender"
                            AllowMultiRowEdit="true" Height="510px" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow_1"
                            OnNeedDataSource="grdInvoiceDetail_NeedDataSource" OnItemDataBound="grdInvoiceDetail_ItemDataBound"
                            TabIndex="-1" GridLines="Both" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                            AllowSorting="true" OnSortCommand="grdInvoiceDetail_SortCommand">
                            <ExportSettings>
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" Width="100%" ShowFooter="true">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" Text="Download" CssClass="btn_Red"
                                        runat="server" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridTemplateColumn DataField="Office" UniqueName="Office" HeaderText="Office"
                                        SortExpression="Office" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnToolTip" Style="color: Blue" runat="server" Text='<%#Eval("Office")%>'
                                                OnClick="lnkbtnToolTip_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn DataField="Doctor" UniqueName="Doctor" HeaderText="Doctor"
                                        SortExpression="Doctor" HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDoctor" runat="server" Text='<%#Eval("Doctor")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <%--<telerik:GridBoundColumn DataField="Doctor" UniqueName="Doctor" HeaderText="Doctor"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                    </telerik:GridBoundColumn>--%>
                                    <telerik:GridTemplateColumn DataField="GroupBy" UniqueName="GroupBy" HeaderText="Group By"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGroupBy" runat="server" Text='<%#Eval("GroupBy")%>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="New Cases" UniqueName="New Cases" HeaderText="New Cases"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                        FooterStyle-HorizontalAlign="Center">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Redo Cases" UniqueName="Redo Cases" HeaderText="Redo Cases"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                        FooterStyle-HorizontalAlign="Center">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="New Units" UniqueName="New Units" HeaderText="New Units"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                        FooterStyle-HorizontalAlign="Center">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Redo Units" UniqueName="Redo Units" HeaderText="Redo Units"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Int32" ReadOnly="true" Aggregate="Sum" FooterText=" " FooterStyle-Font-Bold="true"
                                        FooterStyle-HorizontalAlign="Center">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Cases Redo %" UniqueName="Cases Redo %" HeaderText="Redo Cases %"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}"
                                        FooterStyle-HorizontalAlign="Center">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Units Redo %" UniqueName="Units Redo %" HeaderText="Redo Units %"
                                        HeaderStyle-Width="45px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.Decimal" ReadOnly="true" FooterStyle-Font-Bold="true" DataFormatString="{0:n}"
                                        FooterStyle-HorizontalAlign="Center">
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowKeyboardNavigation="true">
                                <Scrolling AllowScroll="false" SaveScrollPosition="false" EnableVirtualScrollPaging="false"
                                    UseStaticHeaders="true" />
                                <KeyboardNavigationSettings FocusKey="G" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                </tr>
            </table>
        </asp:Panel>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>

        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
